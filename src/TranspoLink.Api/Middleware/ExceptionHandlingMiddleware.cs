using System.ComponentModel.DataAnnotations;
using System.Net;
using TranspoLink.SharedKernel.Exceptions;
using TranspoLink.SharedKernel.Response;

namespace TranspoLink.Api.Middleware

{

    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> logger;

        public ExceptionHandlingMiddleware(RequestDelegate next,ILogger<ExceptionHandlingMiddleware> logger)

        {
            _next = next;
            this.logger = logger;
        }
        public async Task InvokeAsync(HttpContext context)

        {
            try
            {
                await _next(context);

            }
            catch (Exception ex)

            {
                logger.LogError(ex, "An unhandled exception occured!");
                await HandleExceptionAsync(context, ex);

            }
        }
        private static Task HandleExceptionAsync(HttpContext context, Exception exception)

        {
            context.Response.ContentType = "application/json";

            var statusCode = exception switch
            {
                ValidationExceptions => HttpStatusCode.UnprocessableEntity,
                NotFoundException=>HttpStatusCode.NotFound,
                ForbiddenException=>HttpStatusCode.Forbidden,
                UnauthorizedAccessException=>HttpStatusCode.Unauthorized,
                ConflictException=>HttpStatusCode.Conflict,
                _=>HttpStatusCode.InternalServerError
            };

            context.Response.StatusCode = (int)statusCode;

            var errorMessages = exception.Message
                .Split(" | ", StringSplitOptions.RemoveEmptyEntries)
                .ToList();


            var response = ApiResponse<object>.Fail(
                message: statusCode == HttpStatusCode.InternalServerError ? "An unexpected error occurred." : exception.Message, errors: errorMessages);

            return context.Response.WriteAsJsonAsync(response);
        }

    }

}


