using Microsoft.AspNetCore.Builder;
using Bicep.Local.Extension.Host.Extensions;
using Microsoft.Extensions.DependencyInjection;
using SayHelloExtension.Handlers;

var builder = WebApplication.CreateBuilder();

builder.AddBicepExtensionHost(args);
builder.Services.AddHttpClient();
builder.Services
    .AddBicepExtension(
        name: "SayHelloExtension",
        version: "0.0.1",
        isSingleton: true,
        typeAssembly: typeof(Program).Assembly)
    .WithResourceHandler<SayHelloHandler>();

var app = builder.Build();

app.MapBicepExtension();

await app.RunAsync();
