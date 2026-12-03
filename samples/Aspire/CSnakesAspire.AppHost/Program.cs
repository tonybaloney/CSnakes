var builder = DistributedApplication.CreateBuilder(args);

var pg = builder.AddPostgres("postgres")
    .WithPgAdmin()
    .AddDatabase("weather");

var apiService = builder.AddDotnetProject("apiservice", "../CSnakesAspire.ApiService/CSnakesAspire.ApiService.csproj")
    .WithReference(pg)
    .WaitFor(pg);

builder.AddDotnetProject("webfrontend", "../CSnakesAspire.Web/CSnakesAspire.Web.csproj")
    .WithExternalHttpEndpoints()
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
