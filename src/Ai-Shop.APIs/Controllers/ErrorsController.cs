using Ai_Shop.APIs.Errors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ai_Shop.APIs.Controllers
{
    [Route("errors/{code}")]
    [ApiController] //Handle NotFound EndPoint
    [ApiExplorerSettings(IgnoreApi = true)]//if you have controller with no Doc
    public class ErrorsController : ControllerBase
    {
        public ActionResult Error(int code)
        {
            return NotFound(new ApiResponse(code));
        }
    }
}
