
using Log.Application.Consumers;
using Log.Domain;
using Log.Infrastructure.Repositories;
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
var databaseName = builder.Configuration["MongoDatabaseName"] ?? "LogDb";
var rabbitHost = builder.Configuration["RabbitMQ:Host"] ?? "rabbitmq";



var mongoUrlBuilder = new MongoDB.Driver.MongoUrlBuilder(connectionString)
{
    DatabaseName = databaseName
};
var finalConnectionString = mongoUrlBuilder.ToString();


Serilog.Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.MongoDB(finalConnectionString, collectionName: "ApplicationLogs")
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();

builder.Host.UseSerilog();


builder.Services.AddControllers();

builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.AddSingleton<IMongoClient>(new MongoClient(connectionString));

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<ProductCreatedEventConsumer>();
    x.AddConsumer<CategoryCreatedEventConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(rabbitHost, "/", h =>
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

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ProductFlow Log Service API",
        Version = "v1.0.0",
        Description = "Microservice Log Management"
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
