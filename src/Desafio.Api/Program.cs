using Desafio.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddExtensions(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.AddTaskRoutes();
app.AddProjectRoutes();
app.Run();
