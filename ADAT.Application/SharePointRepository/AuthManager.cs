
using System.Collections.Concurrent;
using System.Security;
using System.Text.Json;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Client;
using ADATAuditProcessApp.Helper;
using ADATAuditProcessApp.Helpers;

namespace SampleProjectAPI.Models
{
    public class AuthManager : IDisposable
    {

        private static readonly HttpClient httpClient = new HttpClient();
        private string tokenEndpoint;//= "https://login.microsoftonline.com/common/oauth2/token";
        // Replace with Azure AD Client ID  -Generated in above Steps
        private string defaultAADAppId;// = "94441722-d397-47da-b726-33bc924ef127"; // client id

        // Token cache handling  
        private static readonly SemaphoreSlim semaphoreSlimTokens = new SemaphoreSlim(1);
        private AutoResetEvent tokenResetEvent = null;
        private readonly ConcurrentDictionary<string, string> tokenCache = new ConcurrentDictionary<string, string>();
        private bool disposedValue;

        public static AppSettings? _appSettings;

        private static APIErrorHelper _aPIErrorHelper;
        public AuthManager(AppSettings appSettings)
        {

            _appSettings = appSettings;
            defaultAADAppId = _appSettings.DefaultAADAppId;
            tokenEndpoint = _appSettings.TokenEndpoint;
        }
        internal class TokenWaitInfo
        {
            public RegisteredWaitHandle Handle = null;
        }

        public ClientContext GetContext(Uri web, string userPrincipalName, SecureString userPassword)
        {
            try
            {
                var context = new ClientContext(web);

                context.ExecutingWebRequest += (sender, e) =>
                {
                    string accessToken = EnsureAccessTokenAsync(new Uri($"{web.Scheme}://{web.DnsSafeHost}"), userPrincipalName, new System.Net.NetworkCredential(string.Empty, userPassword).Password).GetAwaiter().GetResult();
                    e.WebRequestExecutor.RequestHeaders["Authorization"] = "Bearer " + accessToken;
                };

                return context;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        public async Task<string> EnsureAccessTokenAsync(Uri resourceUri, string userPrincipalName, string userPassword)
        {
            string accessTokenFromCache = TokenFromCache(resourceUri, tokenCache);
            if (accessTokenFromCache == null)
            {
                await semaphoreSlimTokens.WaitAsync().ConfigureAwait(false);
                try
                {
                    // No async methods are allowed in a lock section  
                    string accessToken = await AcquireTokenAsync(resourceUri).ConfigureAwait(false);
                    Console.WriteLine($"Successfully requested new access token resource {resourceUri.DnsSafeHost} for user {userPrincipalName}");
                    AddTokenToCache(resourceUri, tokenCache, accessToken);

                    // Register a thread to invalidate the access token once's it's expired  
                    tokenResetEvent = new AutoResetEvent(false);
                    TokenWaitInfo wi = new TokenWaitInfo();
                    wi.Handle = ThreadPool.RegisterWaitForSingleObject(
                        tokenResetEvent,
                        async (state, timedOut) =>
                        {
                            if (!timedOut)
                            {
                                TokenWaitInfo internalWaitToken = (TokenWaitInfo)state;
                                if (internalWaitToken.Handle != null)
                                {
                                    internalWaitToken.Handle.Unregister(null);
                                }
                            }
                            else
                            {
                                try
                                {
                                    // Take a lock to ensure no other threads are updating the SharePoint Access token at this time  
                                    await semaphoreSlimTokens.WaitAsync().ConfigureAwait(false);
                                    RemoveTokenFromCache(resourceUri, tokenCache);
                                    Console.WriteLine($"Cached token for resource {resourceUri.DnsSafeHost} and user {userPrincipalName} expired");
                                }
                                catch (Exception ex)
                                {
                                    _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                                    Console.WriteLine($"Something went wrong during cache token invalidation: {ex.Message}");
                                    RemoveTokenFromCache(resourceUri, tokenCache);
                                }
                                finally
                                {
                                    semaphoreSlimTokens.Release();
                                }
                            }
                        },
                        wi,
                        (uint)CalculateThreadSleep(accessToken).TotalMilliseconds,
                        true
                    );

                    return accessToken;

                }

                catch (Exception ex)
                {
                    _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                    throw;
                }
                finally
                {
                    semaphoreSlimTokens.Release();
                }
            }
            else
            {
                Console.WriteLine($"Returning token from cache for resource {resourceUri.DnsSafeHost} and user {userPrincipalName}");
                return accessTokenFromCache;
            }
        }

        public async Task<string> AcquireTokenAsync(Uri resourceUri)
        {
            try
            {
                string resource = $"{resourceUri.Scheme}://{resourceUri.DnsSafeHost}";

                var clientId = defaultAADAppId;
                string username = _appSettings.SpUserName;
                string password = _appSettings.SpPassword;
                var body = $"resource={resource}&client_id={clientId}&grant_type=password&username={HttpUtility.UrlEncode(username)}&password={HttpUtility.UrlEncode(password)}";
                using (var stringContent = new StringContent(body, Encoding.UTF8, "application/x-www-form-urlencoded"))
                {

                    var result = await httpClient.PostAsync(tokenEndpoint, stringContent).ContinueWith((response) =>
                    {
                        return response.Result.Content.ReadAsStringAsync().Result;
                    }).ConfigureAwait(false);

                    var tokenResult = JsonSerializer.Deserialize<JsonElement>(result);
                    var token = tokenResult.GetProperty("access_token").GetString();
                    return token;
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        private static string TokenFromCache(Uri web, ConcurrentDictionary<string, string> tokenCache)
        {
            try
            {
                if (tokenCache.TryGetValue(web.DnsSafeHost, out string accessToken))
                {
                    return accessToken;
                }

                return null;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        private static void AddTokenToCache(Uri web, ConcurrentDictionary<string, string> tokenCache, string newAccessToken)
        {
            try
            {
                if (tokenCache.TryGetValue(web.DnsSafeHost, out string currentAccessToken))
                {
                    tokenCache.TryUpdate(web.DnsSafeHost, newAccessToken, currentAccessToken);
                }
                else
                {
                    tokenCache.TryAdd(web.DnsSafeHost, newAccessToken);
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        private static void RemoveTokenFromCache(Uri web, ConcurrentDictionary<string, string> tokenCache)
        {
            try
            {
                tokenCache.TryRemove(web.DnsSafeHost, out string currentAccessToken);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        private static TimeSpan CalculateThreadSleep(string accessToken)
        {
            try
            {

                var token = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(accessToken);
                var lease = GetAccessTokenLease(token.ValidTo);
                lease = TimeSpan.FromSeconds(lease.TotalSeconds - TimeSpan.FromMinutes(5).TotalSeconds > 0 ? lease.TotalSeconds - TimeSpan.FromMinutes(5).TotalSeconds : lease.TotalSeconds);
                return lease;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        private static TimeSpan GetAccessTokenLease(DateTime expiresOn)
        {
            try
            {
                DateTime now = DateTime.UtcNow;
                DateTime expires = expiresOn.Kind == DateTimeKind.Utc ? expiresOn : TimeZoneInfo.ConvertTimeToUtc(expiresOn);
                TimeSpan lease = expires - now;
                return lease;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        protected virtual void Dispose(bool disposing)
        {
            try
            {
                if (!disposedValue)
                {
                    if (disposing)
                    {
                        if (tokenResetEvent != null)
                        {
                            tokenResetEvent.Set();
                            tokenResetEvent.Dispose();
                        }
                    }

                    disposedValue = true;
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public void Dispose()
        {
            try
            {
                // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method  
                Dispose(disposing: true);
                GC.SuppressFinalize(this);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
    }
}
