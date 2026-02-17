using API.Exceptions;
using Application;
using Application.Behaviors;
using Application.Common.Interfaces;
using FluentValidation;
using infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlite("Data Source = todo.db"));

builder.Services.AddMediatR(options =>
{
    options.RegisterServicesFromAssembly(typeof(IAssemblyMarker).Assembly);
});

builder.Services.AddControllers();

builder.Services.AddValidatorsFromAssembly(typeof(IAssemblyMarker).Assembly);

builder.Services.AddTransient(typeof(IPipelineBehavior<,>),typeof(ValidationBehavior<,>));

builder.Services.AddScoped<IAppDbContext ,AppDbContext>();

var app = builder.Build();

app.UseExceptionHandler();

app.MapControllers();

app.Run();
