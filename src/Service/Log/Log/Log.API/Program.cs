
using Log.Application.Consumers;
using Log.Infrastructure.Services;
using MassTransit;
using Microsoft.OpenApi;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using Serilog;





BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("MongoConnection");
var databaseName = builder.Configuration["MongoDatabaseName"];

var mongoClient = new MongoClient(connectionString);

var mongoDatabase = mongoClient.GetDatabase(databaseName);

Serilog.Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.MongoDB(
        database: mongoDatabase,
        collectionName: "ApplicationLogs")
    .Enrich.FromLogContext()
    .CreateLogger();



builder.Host.UseSerilog();
// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddMassTransit(x =>
{
    // 1. ADIM: Consumer sýnýflarýný MassTransit'e kaydet (Hata buradaydý)
    x.AddConsumer<ProductCreatedEventConsumer>();
    x.AddConsumer<CategoryCreatedEventConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        cfg.ReceiveEndpoint("product-created-event-queue", e =>
        {
            e.ConfigureConsumer<ProductCreatedEventConsumer>(context);
        });

        cfg.ReceiveEndpoint("category-created-event-queue", e =>
        {
            e.ConfigureConsumer<CategoryCreatedEventConsumer>(context);
        });
    });
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{

    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ProductFlowServer API",
        Version = "v1.0.0",
        Description = "FullStack Developer - 1. Aþama Task"
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
