using Eurotherm.SecMan.BL;
using Eurotherm.SecMan.BL.PendingChangesManager;
using Eurotherm.SecMan.BL.PendingChangesManager.Helpers;
using Eurotherm.SecMan.Data.Entities;
using Eurotherm.SecMan.Data.Repository;
using Eurotherm.SecMan.Data.Repository.GenericRepository;
using Eurotherm.SecMan.Interfaces.PendingChangesManager.Helpers;
using Eurotherm.SecMan.Model.Common.Constants;
using Eurotherm.SecMan.Model.DTOs.ProductDtos;
using Eurotherm.UserAccessManagement.Filters;
using Eurotherm.UserAccessManagement.Handler;
using Eurotherm.UserAccessManagement.Middleware;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Serilog;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.IO.Abstractions;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<Db>(options =>
{
    string databaseFile = Path.Combine(builder.Configuration.GetConnectionString("DBPath"), "SecMan.db");
    string dbPassword = SecMan.Model.Common.RegistryHelper.RetrieveAndDecryptPassword(builder.Configuration);
    string connectionString = new SqliteConnectionStringBuilder
    {
        DataSource = databaseFile,
        Password = dbPassword,
    }.ToString();
    options.UseSqlite(connectionString);
#if DEBUG
    options.UseLoggerFactory(LoggerFactory.Create(builder => builder.AddDebug()));
    options.EnableSensitiveDataLogging(); // only for debugging builds
#endif
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyHeader()
                   .AllowAnyMethod()
                   .WithExposedHeaders(ResponseHeaders.TotalCount, ResponseHeaders.FieldRevert, ResponseHeaders.ObjectRevert);
        });
});

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

builder.Services.AddHttpContextAccessor();
builder.Services.AddFluentValidationAutoValidation()
    .AddFluentValidationClientsideAdapters()
    .AddValidatorsFromAssemblyContaining<AddProductDto>();
builder.Services.AddControllers(options =>
{
    options.Filters.Add(new ModelValidationActionFilter());
})
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.DateFormatString = "yyyy'-'MM'-'dd'T'HH':'mm':'ssZ";
        options.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore;
    });

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("1.0.0", new OpenApiInfo
    {
        Title = "Product API",
        Version = "1.0.0",
        Description = "Product API"
    });
});


builder.Services.AddSingleton<IFileSystem, FileSystem>();
builder.Services.AddScoped<IFileHelper, FileHelper>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IPendingChangesManager, PendingChangesManager>();
builder.Services.AddScoped<IPendingChangesManagerHelper, PendingChangesManagerJSONHelper>();
builder.Services.AddScoped<IProductBl, ProductBl>();
builder.Services.AddScoped<IReviewerBl, ReviewerBl>();
builder.Services.AddScoped<ModelValidationActionFilter>();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(InfoLogCommandHandler).Assembly));

builder.Host.UseSerilog();

var app = builder.Build();


app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseCors("AllowAll");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/1.0.0/swagger.json", "Product API 1.0.0");
        c.DocExpansion(DocExpansion.List);
        c.DefaultModelsExpandDepth(0);
    });
}

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

app.Run();
