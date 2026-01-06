var builder = DistributedApplication.CreateBuilder(args);

//adding any azure resource seems to trigger the behavior
builder.AddAzureAppConfiguration("config");
//builder.AddAzureKeyVault("vault");


var otelCollector = builder.AddOpenTelemetryCollector("otel-collector")
    .WithConfig("./config.yaml")
    .WithAppForwarding();

var apiService = builder.AddProject<Projects.OtelRepro_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.OtelRepro_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
