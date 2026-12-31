using ZissCorp.Shared.KeyVault;
using UserDirectoryService.API.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddZissCorpKeyVault();
builder.Services.AddUserDirectoryApiLayer(builder.Configuration);

var app = builder.Build();

await app.VerifyDatabaseConnectionAsync();
app.ConfigureUserDirectoryPipeline();

app.Run();
