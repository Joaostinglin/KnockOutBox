using KnockOutBox;
using KnockOutBox.Configs;
using KnockOutBox.Extension;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddKnockOutBox()
    .AddKnockOutBoxSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
    .AddKnockOutBoxRabbitMQ(new KnockOutBoxRabbitMqOptions
    {
        HostName = "localhost",
        Port = 5672,
        UserName = "admin",
        Password = "admin123",
        VirtualHost = "/",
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