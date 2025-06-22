using KnockOutBox;
using KnockOutBox.Configs;
using KnockOutBox.Extension;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddKnockOutBox();
builder.Services.AddKnockOutBoxSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
builder.Services.AddKnockOutBoxRabbitMQ(new KnockOutBoxRabbitMqOptions
                                            {
                                                HostName = "localhost",
                                                Port = 5672,
                                                UserName = "admin",
                                                Password = "admin123",
                                                VirtualHost = "/",
                                            });


builder.Services.AddHostedService<Worker>();

builder.Services.AddTransient<IEnqeueEvent, EnqeueEvent>();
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


//TODO:
// criar um worker que executa dem 5 em 5segundos para processas as mensagens