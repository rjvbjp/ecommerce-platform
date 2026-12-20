using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using BuildingBlock.ExceptionHandling.Exceptions;
using BuildingBlock.Contracts.Responses;
using System.Text.Json;
namespace BuildingBlock.ExceptionHandling;

public class ExceptionHandlingMiddleware(IServiceProvider serviceProvider,
                                         ILogger<ExceptionHandlingMiddleware> logger,
                                         RequestDelegate next)
{
 private readonly ILogger<ExceptionHandlingMiddleware> _logger = logger;
 private readonly IServiceProvider _serviceProvider = serviceProvider;
 private readonly RequestDelegate _next = next;
 public async Task InvokeAsync(HttpContext context)
 {
     try
     {
         await _next(context);
     }
     catch (Exception ex)
     {
         await HandleExceptionAsync(context, ex);
     }
 }
  private async Task HandleExceptionAsync(HttpContext context, Exception exception)
  {

      context.Response.ContentType = "application/json";
      var response = context.Response;

      ApiResponse<string> errorResponse = new();
      string logMessage = string.Empty;
      HttpStatusCode statusCode = HttpStatusCode.OK;

      switch (exception)
      {
          case NotFoundException nfEx:
              statusCode = HttpStatusCode.NotFound;
               _logger.LogWarning(nfEx,"Not Found Exception. {message}", nfEx.Message);
             
              errorResponse = ResponseMapper.MapFailure<string>($"Not Found:{nfEx.Message}");
              break;

          case AuthenticationException vEx:
            //   statusCode = HttpStatusCode.BadRequest;
            //   logMessage = $"Business Exception: {vEx.Message}";

            //   errorResponse = new
            //   {
            //       statusCode = (int)statusCode,
            //       message = "Business rule failed for the request.",
            //       errors = vEx.Errors//.ToDictionary(g => g.ToArray())
            //   };
              break;
          case Exceptions.ApplicationException aEx:
              statusCode = HttpStatusCode.InternalServerError;
             _logger.LogWarning(aEx,"Application Exception. {message}", aEx.Message);
              errorResponse = ResponseMapper.MapFailure<string>($"Application failed for the request:{aEx.Message}"); 
              break;
          // FluentValidation exception mapping
          case FluentValidation.ValidationException fvEx:
              statusCode = HttpStatusCode.BadRequest;
              var validationErrors = fvEx.Errors
                  .GroupBy(e => e.PropertyName, e => e.ErrorMessage)
                  .ToDictionary(g => g.Key, g => g.ToArray());
               _logger.LogWarning(fvEx,"Request validation failed. {ValidationErrors}", validationErrors);
               errorResponse = ResponseMapper.MapFailure<string>("Request validation failed.",validationErrors); 
              break;

          default:
              statusCode = HttpStatusCode.InternalServerError;
              _logger.LogError(exception,"Application Exception. {message}", exception.Message);
              errorResponse = ResponseMapper.MapFailure<string>($"UnhandledException:{exception.Message}");
              break;
      }

      _logger.LogInformation(logMessage);

     
      context.Response.StatusCode = (int)statusCode;
      var json = JsonSerializer.Serialize(errorResponse);
      await context.Response.WriteAsync(json);
  }
}