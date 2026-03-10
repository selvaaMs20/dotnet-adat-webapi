
using ADATAuditProcessApp.DBModels;
using ADATAuditProcessApp.ErrorLogModels;
using ADATAuditProcessApp.Helper;
using ADATAuditProcessApp.Repository;
using ADATAuditProcessApp.Repository.Definitions;
using ADATAuditProcessApp.Helpers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using ADATAuditProcessApp.Helper.Interface;
using ADAT.Domain.DBModels;
using ADAT.Application.APIModels;
using Microsoft.OpenApi.Models;
using System.Reflection;
using AngleSharp.Text;
using ADAT.Application.Helper;
using ADAT.Application.Repository.Definitions;
using ADAT.Application.Repository;
using ADAT.Application.ADONET.Interface;
using ADAT.Application.ADONET;
using ADAT.Application.Helper.Interface;

var builder = WebApplication.CreateBuilder(args);

//Add services to the container.

var configuration = builder.Configuration;
var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
if(env!=null)
    configuration.AddJsonFile($"appsettings.{env}.json", true, true);
else
    configuration.AddJsonFile($"appsettings.json", true, true);

builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));
builder.Services.Configure<AppRemoteConfig>(builder.Configuration.GetSection("AppRemoteConfig"));


builder.Services.AddScoped<IHomeRepository, HomeRepository>();
builder.Services.AddScoped<ITandFAdminRepository, TandFAdminRepository>();
builder.Services.AddScoped<ICommonRepository, CommonRepository>();
builder.Services.AddScoped<IUserOnBoardRepository, UserOnBoardRepository>();
builder.Services.AddScoped<ITrialBalanceRepository, TrialBalanceRepository>();
builder.Services.AddScoped<IRiskITProcessRepository, RiskITProcessRepository>();
builder.Services.AddScoped<INetworkRepository, NetworkRepository>();
builder.Services.AddScoped<IAuditClientOnBoardingRepository, AuditClientOnBoardingRepository>();
builder.Services.AddScoped<IEngagementOnBoardingRepository, EngagementOnBoardingRepository>();
builder.Services.AddScoped<IAuditTrialInfoRepository, AuditTrialInfoRepository>();
builder.Services.AddScoped<IRiskRepository, RiskRepository>();
builder.Services.AddScoped<IExcelCreationRepository, ExcelCreationRepository>();
builder.Services.AddScoped<ICommonService, CommonService>();
builder.Services.AddScoped<IChecklistResponseRespository, ChecklistResponseRepository>();
builder.Services.AddScoped<IChecklistQuestionsRepository, ChecklistQuestionsRepository>();
builder.Services.AddScoped<IBLDal , BLDal>();
builder.Services.AddScoped<APIErrorHelper>();
builder.Services.AddScoped<GraphHelper>();
builder.Services.AddScoped<IDataSeedingRepository, DataSeedingRepository>();
builder.Services.AddScoped<IExcelHelper, ExcelHelper>();
builder.Services.AddScoped<IDateTimeConverterRepository, DateTimeConverterRepository>();


builder.Services.AddDbContext<ADATDBContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("ADATDB"));
    options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
    options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTrackingWithIdentityResolution);
});
builder.Services.AddDbContext<ErrorLogContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("ADATDB"));
    options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
    options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTrackingWithIdentityResolution);
});
builder.Services.AddCors(c =>
{
    c.AddPolicy("AllowOrigin", options => options.AllowAnyOrigin().AllowAnyMethod()
      .AllowAnyHeader());
});
//var env=Environment.GetEnvironmentVariable("");
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();
builder.Services.AddSwaggerGen(c =>
{
    // Set the comments path for the Swagger JSON and UI.
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});



var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
app.UseSwaggerUI(setting => setting.DisplayRequestDuration());
//}
app.UseCors(options => options.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
