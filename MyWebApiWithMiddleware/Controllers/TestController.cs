using Microsoft.AspNetCore.Mvc;
using MyWebApiWithMiddleware.Exceptions;

namespace MyWebApiWithMiddleware.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet("throw")]
        public IActionResult Throw()
        {
            throw new Exception("Something went terribly wrong!");
        }

        [HttpGet("app-ex")]
        public IActionResult AppException()
        {
            throw new AppException("Business rule violated", 422); // 422 Unprocessable Entity
        }

        [HttpGet("notfound")]
        public IActionResult NotFoundEx()
        {
            throw new KeyNotFoundException("The resource was not found");
        }

        [HttpGet("ok")]
        public IActionResult OkEndpoint()
        {
            return Ok(new { message = "This works!" });
        }
    }
}
