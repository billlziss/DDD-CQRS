using ZissCorp.Shared.KeyVault;
using StaticDataService.API.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddZissCorpKeyVault();
builder.Services.AddStaticDataApiLayer(builder.Configuration);

var app = builder.Build();

await app.VerifyDatabaseConnectionAsync();
app.ConfigureStaticDataPipeline();

app.Run();
