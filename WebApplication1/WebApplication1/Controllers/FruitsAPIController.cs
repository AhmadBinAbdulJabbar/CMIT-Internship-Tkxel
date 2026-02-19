using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FruitsAPIController : ControllerBase
    {
        public List<string> fruits = new List<string>() { "Apple", "Banana", "Mango", "Cherry", "Grapes" };

        [HttpGet]
        public ActionResult<List<string>> GetFruits()
        {
            return fruits;
        }

        [HttpGet("{id}")]
        public ActionResult<string> GetFruits(int id)
        {
            return fruits.ElementAt(id);
        }
    }
}
