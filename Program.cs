using OpenFinance_AuthTokenPersistenceApi;
using OpenFinance_AuthTokenPersistenceApi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

bool isEncrypted = builder.Configuration.GetValue<bool>("ConnectionStrings:IsEncrypted");

string encryptedConnectionString = builder.Configuration.GetConnectionString("OpenFinance_AuthTokenPersistenceApiContext") ?? "";

if (string.IsNullOrEmpty(encryptedConnectionString))
{
    throw new InvalidOperationException("Encrypted connection string is null or empty.");
}

string decryptedConnectionString = isEncrypted ? EncryptDecrypt.Decrypt(encryptedConnectionString) : encryptedConnectionString;

builder.Services.AddDbContext<OpenFinance_AuthTokenPersistenceApiContext>(options =>
    options.UseSqlServer(decryptedConnectionString ?? throw new InvalidOperationException("Connection string 'OpenFinance_AuthTokenPersistenceApiContext' not found.")));

builder.Services.AddMemoryCache();

builder.Services.AddHttpClient("CoreBank", client =>
{
    client.Timeout = TimeSpan.FromSeconds(120);
})
.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) =>
    {
        if (errors != System.Net.Security.SslPolicyErrors.None)
        {
            return false;
        }
        return true;
    }
});


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Host.UseSerilog((context, configuration) => configuration.ReadFrom.Configuration(context.Configuration));

var app = builder.Build();

app.UseDeveloperExceptionPage();
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

//app.UseStaticFiles();
app.UseDirectoryBrowser(new DirectoryBrowserOptions
{
    FileProvider = new PhysicalFileProvider(
            Path.Combine(app.Environment.ContentRootPath, "logs")),
    RequestPath = "/logs"
});
app.UseFileServer(new FileServerOptions
{
    FileProvider = new PhysicalFileProvider(
            Path.Combine(app.Environment.ContentRootPath, "logs")),
    RequestPath = "/logs",
    EnableDefaultFiles = true
});

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
