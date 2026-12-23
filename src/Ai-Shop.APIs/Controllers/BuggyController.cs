    using Ai_Shop.APIs.Errors;
using Ai_Shop.Core.Entities;
using Ai_Shop.Repository.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ai_Shop.APIs.Controllers
{
   
    public class BuggyController : APIBaseController
    {
        private readonly StoreContext dbContext;

        public BuggyController(StoreContext _dbContext)
        {
            dbContext = _dbContext;
        }

        [HttpGet("notfound")]
        public ActionResult GetNotFoundReq()
        {
            var product = dbContext.Products.Find(100); //Products No =>100
             if (product == null)
                return NotFound(new ApiResponse(404));

            return Ok(product);
        }

        [HttpGet("servererror")]
        public ActionResult GetServerErorr()
        {
            var product = dbContext.Products.Find(100);
            var prductToReturn = product.ToString(); //Will Throw Exception Type of [NullReferenceException]

            return Ok(prductToReturn);
        }

        [HttpGet("badrequest")]
        public ActionResult GetBadRequest()
        {
            return BadRequest(new ApiResponse(400));
        }

        [HttpGet("badrequst/{id}")]
        public ActionResult GetBadRequest(int id) // Vaildation Error
        {
            return Ok();
        }

        [HttpGet("unauthorized")]
        public ActionResult GetUnauthorizedError()
        {
            return Unauthorized(new ApiResponse(401));
        }

    }
}
