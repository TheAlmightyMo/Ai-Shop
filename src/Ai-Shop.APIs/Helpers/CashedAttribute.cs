using Ai_Shop.Core.Services.contract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace Ai_Shop.APIs.Helpers
{
    public class CashedAttribute : Attribute, IAsyncActionFilter
    {
        private readonly int _timeToLiveInSeconds;

        public CashedAttribute(int timeToLiveInSeconds)
        {
            _timeToLiveInSeconds = timeToLiveInSeconds;
        }
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var responseCashService= context.HttpContext.RequestServices.GetRequiredService<IResponseCashService>();
            //Ask CLR for Creating object from "IResponseCashService" Explictily

            var  cashKey = GenerateCashKeyFromRequest(context.HttpContext.Request);

            var response = await responseCashService.GetCashedResponseAsync(cashKey);
            if(!string.IsNullOrEmpty(response) ) 
            {
                var result = new ContentResult()
                {
                    Content = response,
                    ContentType = "application/json",
                    StatusCode = 200,
                };
                context.Result = result;
                return;
            }

            var ExecutedActionContext =  await next.Invoke();    
            //Invoke to Execute to Next Action Filter or Action ItSelt 
            if(ExecutedActionContext.Result is OkObjectResult okObjectResult && okObjectResult.Value is not null)
            {
                await responseCashService.CashResponseAsync(cashKey, okObjectResult.Value, TimeSpan.FromSeconds(_timeToLiveInSeconds));
            }

        }

        private string GenerateCashKeyFromRequest(HttpRequest request)
        {
            var KeyBuilder = new StringBuilder();

            KeyBuilder.Append(request.Path); //api/Product 
            foreach (var (key,value) in request.Query)
            {
                KeyBuilder.Append($"|{key}-{value}");
            }

            return KeyBuilder.ToString();
        }
    }
}
