using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OnlinePizzaAPI.Controllers
{
    [Route("api/[controller]/{id}")]
    [ApiController]


    public class HelloController : ControllerBase
    {
        [HttpGet]
        [Route("coun")]
        public string[] Countries()
        {
            string[] c = { "india", "canada", "uk", "us" };
            return c;
        }


        [HttpGet]
        [Route("stud")]
        public string[] Students(string id)
        {
            string[] c = { "Raj", "Vijaya", "Ram", "Arjun" ,"Ajay"};
            return c.Where(c=>c.StartsWith(id)).ToArray();
        }
    }
}


