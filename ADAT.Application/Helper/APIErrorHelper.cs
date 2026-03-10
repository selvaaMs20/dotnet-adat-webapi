
using ADAT.Application.APIModels;
using ADATAuditProcessApp.DBModels;
using ADATAuditProcessApp.ErrorLogModels;
using ADATAuditProcessApp.Helper;
using ADATAuditProcessApp.Mapper;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ADATAuditProcessApp.Helpers
{
    public class APIErrorHelper
    {
        private readonly ErrorLogContext _errorLogContext;


        public APIErrorHelper(ErrorLogContext errorLogContext)
        {
            _errorLogContext = errorLogContext;
        }


        public void CreateErrorLogs(string ErrorMessage, string StackTrace, string logTraceId = "")
        {
            try
            {
                ErrorLogsDto fgliErroLogs = new ErrorLogsDto();
                fgliErroLogs.LogTime = getDateTimeIST();
                fgliErroLogs.ErrorMessage = ErrorMessage.ToString();
                fgliErroLogs.StackTrace = StackTrace.ToString();
                fgliErroLogs.LogTraceId = logTraceId;

                //_errorLogContext.ErrorLogs.Add(fgliErroLogs);

                _errorLogContext.ErrorLogs.Add(AutoMapping.Mapper.Map<ADATAuditProcessApp.ErrorLogModels.ErrorLog>(fgliErroLogs));
                _errorLogContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        private DateTime getDateTimeIST()
        {
            return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.Now, "India Standard Time");
        }
    }
}
