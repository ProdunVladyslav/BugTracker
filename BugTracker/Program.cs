using Application;
using Application.Repositories.Implementation;
using Application.Repositories.Interfaces;
using DotNetEnv;
using Infrastructure.Services;
using Infrastructure.UseCases.Tickets;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var envPath = Path.Combine(builder.Environment.ContentRootPath, ".env");
if (File.Exists(envPath))
    Env.Load(envPath);

builder.Configuration.AddEnvironmentVariables();


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration["ConnectionStrings:DefaultConnection"]));


builder.Services.AddApplicationInsightsTelemetry(builder.Configuration);
 

builder.Services.AddSingleton(new BlobStorageOptions
{
    ConnectionString = builder.Configuration["BlobStorage_ConnectionString"] ?? "",
    ContainerName = builder.Configuration["BlobStorage_ContainerName"] ?? ""
});
builder.Services.AddScoped<BlobStorageService>();


builder.Services.AddSingleton(new OpenAIVisionOptions
{
    Endpoint = builder.Configuration["OpenAIVision_Endpoint"] ?? "",
    ApiKey = builder.Configuration["OpenAIVision_ApiKey"] ?? "",
    DeploymentName = builder.Configuration["OpenAIVision_DeploymentName"] ?? ""
});
builder.Services.AddScoped<OpenAIVisionService>();


builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUnitOfWork, EFUnitOfWork>();
builder.Services.AddScoped<ITicketRepository, TicketRepository>();


builder.Services.AddScoped<CreateTicketUseCase>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthorization();
app.MapControllers();

app.Run();