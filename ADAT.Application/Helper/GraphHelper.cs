using ADATAuditProcessApp.Helper;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.Helper
{
    public class GraphHelper
    {
        private readonly AppSettings _appSettings;

        public GraphHelper(IOptions<AppSettings> appSettings)
        {
            _appSettings = appSettings.Value;
        }

        // Get SiteId and DriveId
        public async Task<string> GetAccessTokenAsync()
        {
            var authority = $"https://login.microsoftonline.com/{_appSettings.TenantId}";
            var clientApp = ConfidentialClientApplicationBuilder.Create(_appSettings.SiteClientId)
                .WithClientSecret(_appSettings.SiteClientSec)
                .WithAuthority(new Uri(authority))
                .Build();

            var scopes = new[] { "https://graph.microsoft.com/.default" };
            var authResult = await clientApp.AcquireTokenForClient(scopes).ExecuteAsync();
            return authResult.AccessToken;
        }


        public async Task<string> GetSiteIdAsync(string sitePath, string accessToken)
        {
             var requestUri = $"{sitePath}?$select=id";

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                try
                {
                    var response = await httpClient.GetAsync(requestUri);
                    response.EnsureSuccessStatusCode();

                    var siteResponse = await response.Content.ReadAsStringAsync();
                    var siteId = JObject.Parse(siteResponse)["id"].ToString();
                    return siteId;
                }
                catch (HttpRequestException ex)
                {
                    Console.WriteLine($"Error getting site ID: {ex.Message}");
                    return null;
                }
            }
        }
        public async Task<string> GetDriveIdAsync(string siteId, string engagementCode, string accessToken)
        {
            var graphApiUrl = "https://graph.microsoft.com/v1.0";
            var requestUri = $"{graphApiUrl}/sites/{siteId}/drives";

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                try
                {
                    var response = await httpClient.GetAsync(requestUri);
                    response.EnsureSuccessStatusCode();
                    var drivesResponse = JObject.Parse(await response.Content.ReadAsStringAsync());
                    var driveId = drivesResponse["value"].FirstOrDefault(d => (string)d["name"] == engagementCode)?["id"]?.ToString();
                    return driveId;
                }
                catch (HttpRequestException ex)
                {
                    Console.WriteLine($"Error getting drive ID: {ex.Message}");
                    return null;
                }
            }
        }

    }
}
