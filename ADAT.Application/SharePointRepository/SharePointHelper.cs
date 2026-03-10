

using ADATAuditProcessApp.Helper;
using ADATAuditProcessApp.Helpers;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using System;
using System.Text.Json.Serialization;
using ADATAuditProcessApp;
using ADAT.Application.APIModels;

namespace SampleProjectAPI.Models
{
    public class SharePointHelper
    {
        public readonly AppSettings _appSettings;
        private static APIErrorHelper _aPIErrorHelper;
        public SharePointHelper(APIErrorHelper aPIErrorHelper, AppSettings appSettings)
        {
            _aPIErrorHelper = aPIErrorHelper;
            _appSettings = appSettings;
        }


        public string GetAppSettingsURL()
        {
            try
            {
                if (_appSettings == null)
                    return "No appsetting";
                string ss = _appSettings.AuditFirmSiteURL + "_" + _appSettings.AddAuditFileURL;
                return ss;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string UploadFileInSharePointSite(string base64, string fileName, bool isAuditFirm)
        {

            string? addAuditFileURL = _appSettings.AddAuditFileURL;// "/_api/web/GetFolderByServerRelativeUrl('/sites/ADATDEV/Shared%20Documents/AuditFirm')/Files/add(url='{0}.pdf',overwrite=true)"; //"{0}/_api/lists/getbytitle('{1}')/items?$top=10&$select=" + DataColumn + "&$orderby=Modified desc";
            string? addNetworkFileURL = _appSettings.AddNetworkFileURL; //"/_api/web/GetFolderByServerRelativeUrl('/sites/ADATDEV/Shared%20Documents/NetworkFirm')/Files/add(url='{0}.pdf',overwrite=true)"; //"{0}/_api/lists/getbytitle('{1}')/items?$top=10&$select=" + DataColumn + "&$orderby=Modified desc";

            string? auditFolderExistURL = _appSettings.AuditFolderExistURL; // "/_api/web/GetFolderByServerRelativeUrl('/sites/ADATDEV/Shared%20Documents/AuditFirm')/Exists";
            string? networkFolderExistURL = _appSettings.NetworkFolderExistURL; // "/_api/web/GetFolderByServerRelativeUrl('/sites/ADATDEV/Shared%20Documents/NetworkFirm')/Exists";

            string? addAuditFolderURL = _appSettings.AddAuditFolderURL; //"/_api/web/GetFolderByServerRelativeUrl('/sites/ADATDEV/Shared%20Documents')/folders";
            string? addNetworkFolderURL = _appSettings.AddNetworkFolderURL; //"/_api/web/GetFolderByServerRelativeUrl('/sites/ADATDEV/Shared%20Documents')/folders";
            string sharePointUrl = string.Empty;
            
            try
            {
                var results = new List<Data>();
                SharePointAPIHelper sharePointAPIHelper = new SharePointAPIHelper(_aPIErrorHelper, _appSettings);
                string sharepointSiteUrl = Convert.ToString(_appSettings.SPurl);
                if (!string.IsNullOrEmpty(sharepointSiteUrl))
                {
                    sharePointUrl = isAuditFirm ? sharepointSiteUrl + auditFolderExistURL : sharepointSiteUrl + networkFolderExistURL;

                    // string.Format(DataAPIAllData, sharepointSiteUrl, listname);
                    if (!string.IsNullOrEmpty(sharePointUrl))
                    {
                        SharePointFolderExistResponseDto sharePointFolderExistResponse = JsonConvert.DeserializeObject<SharePointFolderExistResponseDto>(sharePointAPIHelper.GetAPIResponse(sharePointUrl));

                        if (sharePointFolderExistResponse != null && !sharePointFolderExistResponse.d.Exists)
                        {
                            sharePointUrl = string.Empty;
                            sharePointUrl = isAuditFirm ? sharepointSiteUrl + addAuditFolderURL : sharepointSiteUrl + addNetworkFolderURL;
                            sharePointAPIHelper.PostAPICreateFolder(sharePointUrl, isAuditFirm);
                        }

                        sharePointUrl = string.Empty;
                        sharePointUrl = isAuditFirm ? sharepointSiteUrl + string.Format(addAuditFileURL, fileName) : sharepointSiteUrl + string.Format(addNetworkFileURL, fileName);
                        sharePointAPIHelper.PostAPICreateFile(sharePointUrl, base64);

                        if (isAuditFirm)
                            return sharepointSiteUrl + "/Shared%20Documents/AuditFirm/" + fileName + ".pdf";
                        else
                            return sharepointSiteUrl + "/Shared%20Documents/NetworkFirm/" + fileName + ".pdf";
                    }
                    else
                    {
                        throw new Exception("SharePoint site url or Path not provided.");
                    }
                }
                else
                {
                    throw new Exception("SharePoint site url not provided.");
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string CreateTrialBalanceSiteURL(string req, bool subsite = false)
        {
            try
            {
                string? TBSiteURL = _appSettings.TbSiteUrl;
                
                if (!string.IsNullOrEmpty(TBSiteURL))
                {
                    HttpClient httpClient = null;
                    HttpResponseMessage response = null;

                    string content = string.Empty;
                    try
                    {
                        using (httpClient = new HttpClient())
                        {
                            var data = new StringContent(req, Encoding.UTF8, "application/json");
                            response = httpClient.PostAsync(new Uri(TBSiteURL), data).Result;
                            response.EnsureSuccessStatusCode();
                            content = response.Content.ReadAsStringAsync().Result;
                            return "Success" + content;
                        }

                    }
                    catch (Exception ex)
                    {
                        return ex.Message;
                    }
                }
                else
                {
                    return "AuditFirm site url not provided.";
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string CreateUserSiteURL(string req, string action = "UserplanchangeURL")
        {
            try
            {
                string? WebHookURL = _appSettings.AuditFirmSiteURL;
                if (action == "UserplanchangeURL")
                    WebHookURL = _appSettings.UserplanchangeURL;

                if (!string.IsNullOrEmpty(WebHookURL))
                {
                    HttpClient httpClient = null;
                    HttpResponseMessage response = null;

                    string content = string.Empty;
                    try
                    {
                        using (httpClient = new HttpClient())
                        {
                            var data = new StringContent(req, Encoding.UTF8, "application/json");
                            response = httpClient.PostAsync(new Uri(WebHookURL), data).Result;
                            response.EnsureSuccessStatusCode();
                            content = response.Content.ReadAsStringAsync().Result;
                            return "Success" + content;
                        }

                    }
                    catch (Exception ex)
                    {
                        return ex.Message;
                    }
                }
                else
                {
                    return "Userplanchange site url not provided.";
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public string CreateAuditFirmSiteURL(string req,bool subsite=false)
        {
            try
            {
                string? AuditFirmSiteURL = _appSettings.AuditFirmSiteURL;
                if (subsite)
                    AuditFirmSiteURL = _appSettings.AuditFirmClientSiteURL;

                if (!string.IsNullOrEmpty(AuditFirmSiteURL))
                {
                    HttpClient httpClient = null;
                    HttpResponseMessage response = null;

                    string content = string.Empty;
                    try
                    {
                        using (httpClient = new HttpClient())
                        {
                            var data = new StringContent(req, Encoding.UTF8, "application/json");
                            response = httpClient.PostAsync(new Uri(AuditFirmSiteURL), data).Result;
                            response.EnsureSuccessStatusCode();
                            content = response.Content.ReadAsStringAsync().Result;
                            return "Success" + content;
                        }

                    }
                    catch (Exception ex)
                    {
                        return ex.Message;
                    }
                }
                else
                {
                    return "AuditFirm site url not provided.";
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public void CreatePowerShellSiteURL(string req)
        {
            try
            {
                string? SiteURL = _appSettings.PowerShellSiteURL;

                if (!string.IsNullOrEmpty(SiteURL))
                {
                    HttpClient httpClient = null;
                    HttpResponseMessage response = null;

                    string content = string.Empty;
                    try
                    {
                        using (httpClient = new HttpClient())
                        {
                            var data = new StringContent(req, Encoding.UTF8, "application/json");
                            response = httpClient.PostAsync(new Uri(SiteURL), data).Result;
                            response.EnsureSuccessStatusCode();
                            content = response.Content.ReadAsStringAsync().Result;
                        }

                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
                
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string TriggerConsolidationURL(string req)
        {
            try
            {
                if (!string.IsNullOrEmpty(_appSettings.ConsolidationUrl))
                {
                    using (HttpClient httpClient = new HttpClient())
                    {
                        HttpResponseMessage response = httpClient.PostAsync(new Uri(_appSettings.ConsolidationUrl), new StringContent(req, Encoding.UTF8, "application/json")).Result;

                        if (response.IsSuccessStatusCode)
                        {
                            string content = response.Content.ReadAsStringAsync().Result;
                            return $"{ConsolidationConstants.SuccessTrigger}{content}";
                        }
                        else
                            return $"{ConsolidationConstants.FailureTrigger}{response.StatusCode}";
                    }
                }
                else
                    return ConsolidationConstants.ConsolidationURLNotProvided;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                return $"{ConsolidationConstants.Exception}{ex.Message}";
            }
        }

    }
    public class Data
    {
        public string Title { get; set; }
    }
}


