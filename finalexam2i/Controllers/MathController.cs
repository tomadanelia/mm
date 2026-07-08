using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace finalexam2i.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MathController : ControllerBase
    {
        [HttpPost]
        public double Square(double x, double y)
        {
            return x * x + y * y;
        }
    }
}
