using Application;
using AtomCore.CORS;
using AtomCore.ExceptionHandling.RestAPIHandler;
using AtomCore.i18n;
using AtomCore.OpenAPI;
using AttributeInjection.Attributes.ForAbstracts;
using AttributeInjection.Extensions;
using Infrastructure;
using MailService;
using Microsoft.OpenApi.Models;
using Persistence;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAttributeInjection(
    new ApplicationAR(builder.Configuration),
    new InfrastructureAR(builder.Configuration),
    new PersistenceAR());
builder.Services.AddControllers();
builder.Services.AddMailService(builder.Configuration);

builder.Services.AddOpenApi(opt => opt.AddJwtAuthentication());
builder.Services.AddGlobalExceptionJsonResponseCreator();
builder.Services.AddI18n();
builder.Services.AddWeakSecurePolicies();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});


var app = builder.Build();


app.MapOpenApi();
app.MapScalarApiReference(opt =>
{
    opt.Servers = [];
    opt.Theme = ScalarTheme.Purple;
    opt.Title = "FitLink API";
    opt.WithPreferredScheme("Bearer");
});


app.UseGlobalExceptionHandler();
app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();
app.MapControllers();
app.Run();