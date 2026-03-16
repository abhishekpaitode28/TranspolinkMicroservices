namespace TranspoLink.Api.Middleware

{

    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;


        public ExceptionHandlingMiddleware(RequestDelegate next)

        {
            _next = next;

        }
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
        private static Task HandleExceptionAsync(HttpContext context, Exception exception)

        {

            context.Response.ContentType = "application/json";

            context.Response.StatusCode = 500;


            return context.Response.WriteAsJsonAsync(new

            {

                error = "Internal Server Error",

                message = exception.Message

            });

        }

    }

}


