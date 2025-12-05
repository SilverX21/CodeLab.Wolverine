using CodeLab.Wolverine.Api.Data;
using CodeLab.Wolverine.Api.Features.Register;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Wolverine;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddOpenApi();

//here we setup wolverine
builder.Host.UseWolverine();

var connectionString = builder.Configuration.GetConnectionString("wolverine-demo");
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

    var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}

app.UseHttpsRedirection();

app.MapPost("users", async (
    RegisterUser command,
    IMessageBus bus,
    CancellationToken cancellationToken
    ) =>
{
    //we send the command to wolverine to be handled
    //there will be a handler that we need to have set up to process this request, in this case, we have RegisterUserHandler
    await bus.InvokeAsync(command, cancellationToken);
    Results.Ok("User was created!");
})
    .WithName("RegisterUserEndpoint")
    .WithDescription("This endpoint is for user registration");

app.Run();