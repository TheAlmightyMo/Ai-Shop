using Ai_Shop.APIs.Errors;
using System.Net;
using System.Text.Json;

namespace Ai_Shop.APIs.Middlewares
{
    // 3 ways for Middlewares => 1- By Convension 
    // Handel ServerErorrRequest Null
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate nextReq;
        private readonly ILogger<ExceptionMiddleware> logger;
        private readonly IHostEnvironment env;

        public ExceptionMiddleware(RequestDelegate nextReq, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
        {
            this.nextReq = nextReq;
            this.logger = logger;
            this.env = env;
        }

                
        public async Task InvokeAsync(HttpContext context) // HttpContext => ReqMesg + RespMesg
        {
            try
            {
                await nextReq.Invoke(context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message); // In Development 
                // Log Exception in ( Database | Files ) => in Production

                context.Response.ContentType = "application/json"; // Response Header
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;// Response Header

                var response = env.IsDevelopment() ?              // Code                         Message      Details
                               new ApiExceptionResponse((int)HttpStatusCode.InternalServerError, ex.Message, ex.StackTrace.ToString())
                                :                                   // Code                         Message
                                new ApiExceptionResponse((int)HttpStatusCode.InternalServerError, ex.Message);

                var Option = new JsonSerializerOptions() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

                var json = JsonSerializer.Serialize(response, Option);

                await context.Response.WriteAsync(json);

            }

        }
    }
}
