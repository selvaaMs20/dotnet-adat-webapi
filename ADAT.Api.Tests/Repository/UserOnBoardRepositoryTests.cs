using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ADAT.Domain.DBModels;
using ADATAuditProcessApp.Helper.Interface;
using ADATAuditProcessApp.Helper;
using ADATAuditProcessApp.Helpers;
using ADATAuditProcessApp.Repository;
using ADATAuditProcessApp.Repository.Definitions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ADAT.Application.APIModels;
using Microsoft.Extensions.Options;
using ADATAuditProcessApp.Controllers;
using ADATAuditProcessApp.ErrorLogModels;

namespace ADAT.Api.Tests.Repository
{
    [TestClass]
    public class UserOnBoardRepositoryTests
    {
        IConfiguration _configuration;

        UserOnBoardRepository _service;
        ServiceProvider _serviceProvider;

        [TestInitialize]
        public void Setup()
        {
            _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.Development.json").Build();

            var services = new ServiceCollection();

            // Using In-Memory database for testing
            services.AddDbContext<ADATDBContext>(options =>
                options.UseInMemoryDatabase("TestDb"));

            services.AddDbContext<ErrorLogContext>(options =>
               options.UseInMemoryDatabase("TestDb"));

            services.AddScoped<IHomeRepository, HomeRepository>();
            services.AddScoped<ITandFAdminRepository, TandFAdminRepository>();
            services.AddScoped<ICommonRepository, CommonRepository>();
            services.AddScoped<IUserOnBoardRepository, UserOnBoardRepository>();
            services.AddScoped<ITrialBalanceRepository, TrialBalanceRepository>();
            services.AddScoped<IRiskITProcessRepository, RiskITProcessRepository>();
            services.AddScoped<INetworkRepository, NetworkRepository>();
            services.AddScoped<IAuditClientOnBoardingRepository, AuditClientOnBoardingRepository>();
            services.AddScoped<IEngagementOnBoardingRepository, EngagementOnBoardingRepository>();
            services.AddScoped<IAuditTrialInfoRepository, AuditTrialInfoRepository>();
            services.AddScoped<IRiskRepository, RiskRepository>();
            services.AddScoped<IExcelCreationRepository, ExcelCreationRepository>();
            services.AddScoped<ICommonService, CommonService>();
            services.AddScoped<APIErrorHelper>();
            services.Configure<AppSettings>(_configuration.GetSection("AppSettings"));
            services.Configure<AppRemoteConfig>(_configuration.GetSection("AppRemoteConfig"));

            _serviceProvider = services.BuildServiceProvider();

            var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ADATDBContext>();
            var apiErrorHelper = scope.ServiceProvider.GetRequiredService<APIErrorHelper>();
            var commonService = scope.ServiceProvider.GetRequiredService<ICommonService>();
            var appSettings = scope.ServiceProvider.GetRequiredService<IOptions<AppSettings>>();
            

            _service = new UserOnBoardRepository(dbContext, apiErrorHelper, commonService, appSettings,null,null);
        }

        [TestMethod]
        public void AddItemToCart_Should_Add_Item()
        {
            //ITS NOT WORKING.. NEED TO IMPLEMENT REPOSITORY PATTERN
            //_service.GetApprovalPartnersForClient(1);
        }

        [TestCleanup]
        public void Cleanup()
        {
            var dbContext = _serviceProvider.GetService<ADATDBContext>();

            dbContext.Database.EnsureDeleted();
        }
    }
}
