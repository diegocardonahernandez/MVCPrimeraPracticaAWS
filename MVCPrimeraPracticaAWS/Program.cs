using Amazon;
using Amazon.S3;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using Microsoft.EntityFrameworkCore;
using MVCPrimeraPracticaAWS.Data;
using MVCPrimeraPracticaAWS.Repositories;
using MVCPrimeraPracticaAWS.Services;
using System.Text.Json.Nodes;

var builder = WebApplication.CreateBuilder(args);

string secretName = "secreto-examen";
string region = "us-east-2";

IAmazonSecretsManager client = new AmazonSecretsManagerClient(RegionEndpoint.GetBySystemName(region));
GetSecretValueRequest request = new GetSecretValueRequest
{
    SecretId = secretName,
    VersionStage = "AWSCURRENT",
};

GetSecretValueResponse response = await client.GetSecretValueAsync(request);
string secretResponse = response.SecretString;
string connectionString = secretResponse;

try 
{
    var jsonSecret = JsonNode.Parse(secretResponse);
    if (jsonSecret?["AWSMySQL"] != null)
    {
        connectionString = jsonSecret["AWSMySQL"].ToString();
    }
}
catch 
{ 

}

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddAWSService<IAmazonS3>();
builder.Services.AddTransient<ServiceBucketS3>();
builder.Services.AddTransient<RepositoryZapatillas>();

// 2. CONFIGURAMOS EL CONTEXTO CON LA CADENA RECUPERADA DEL SECRET
builder.Services.AddDbContext<ZapatillasContext>(x => x.UseMySQL(connectionString));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
