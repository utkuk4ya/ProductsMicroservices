using Microsoft.AspNetCore.Mvc;
using Products.APP.Domain;

namespace Products.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsDbController : ControllerBase
    {
        [HttpGet, Route("~/api/SeedDb")]
        public IActionResult Seed()
        {
            var dbFactory = new ProductsDbFactory();

            dbFactory.SeedDb();

            return Ok("Database seed successful.");
        }
    }
}
