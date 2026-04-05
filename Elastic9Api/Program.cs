using Elastic.Ingest.Elasticsearch;
using Elastic.Ingest.Elasticsearch.DataStreams;
using Elastic.Serilog.Sinks;
using Elastic.Transport;
using Elastic9Api.Endpoint;
using Elastic9Api.Services;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
const string serviceName = "Elastic9Api";


builder.Services.AddOpenApi();
builder.Services.AddScoped<ISortingService, SortingService>();

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.Elasticsearch(new[] { new Uri("http://localhost:9200") }, opts =>
    {
        // 1. Give it a simple name
        opts.DataStream = new DataStreamName("logs", "dotnet", "api");

        // 2. STOP it from trying to create templates/pings on startup
        opts.BootstrapMethod = BootstrapMethod.None;
    }, transport =>
    {
        transport.Authentication(new BasicAuthentication("elastic", "JimmyPass123"));

        // 3. Bypass the strict version check/ping that is failing
       // transport.ServerCertificateValidationCallback(DefaultCertificateValidations.AllowAll);
    })
    .CreateLogger();

builder.Host.UseSerilog(); 
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.MapInjestingEndpoint();
app.Run();