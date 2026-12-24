using BuildingBlock.ExceptionHandling;
using BuildingBlock.Logging;
using FluentValidation;
using FluentValidation.AspNetCore;
using System.Text.Json.Serialization;
using UserService.Core;
using UserService.Core.Mappers;
using UserService.Core.Validators;
using UserService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddInfrastructure();
builder.Services.AddCore();

//serilog configuration
builder.Services.AddCustomLogging(builder.Configuration);

builder.Services.AddControllers().AddJsonOptions(options => {
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

// auto mapper configuration
builder.Services.AddAutoMapper(c => c.AddMaps(typeof(ApplicationUserMappingProfile).Assembly));
// fluent validation configuration
builder.Services.AddValidatorsFromAssemblyContaining<UserRequestValidator>();
builder.Services.AddFluentValidationAutoValidation();


//Add API explorer services
builder.Services.AddEndpointsApiExplorer();

//Add swagger generation services to create swagger specification
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.WithOrigins("http://localhost:4200")
                    .AllowAnyMethod()
                    .AllowAnyHeader();

    });

});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.MapOpenApi();
}

app.UseCustomRequestLogging();

app.UseRouting();
app.UseSwagger(); //Adds endpoint that can serve the swagger.json
app.UseSwaggerUI(); //Adds swagger UI (interactive page to explore and test API endpoints)

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();
app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
public partial class Program { }