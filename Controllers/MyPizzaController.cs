using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using OnlinePizzaAPI.Models;
using System.Linq.Dynamic.Core;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData;

namespace OnlinePizzaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MyPizzaController : ControllerBase
    {

        webapiContext db = new webapiContext();


        [Produces("application/json")] //shows output only in that format
        [HttpGet]
        [Route("showAll")]
        [EnableQuery]
        public List<pizza> Show()
        {
            return db.pizzas.ToList();
        }
        [HttpGet]
        [Route("showbyname")]
        public IActionResult Showbyname(string pizzaname)
        {
           var res= db.pizzas.Where(c => c.pizzaname == pizzaname).FirstOrDefault();
            if (res == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(res);
            }
        }

        [HttpPost]
        [Route("AddPizza")]
        public IActionResult AddPizza([FromQuery]pizza ob)
        {
            db.pizzas.Add(ob);
            var res = db.SaveChanges();
            if (res > 0)
            {
                return Ok(res);
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpPut]
        [Route("Upd")]
        public IActionResult UpdPizza([FromQuery] pizza ob)
        {
            db.Update(ob);
            var res = db.SaveChanges();
            if (res > 0)
            {
                return Ok(res);
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpDelete]
        [Route("Del")]
        public IActionResult DelPizza(string id)
        {
            db.pizzas.Remove(db.pizzas.Find(id));
            var res = db.SaveChanges();
            if (res > 0)
            {
                return Ok(res);
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpGet]
        [Route("sortbyname")]
        public List<pizza> sortbyname(string columnname)
        {
            //accept col name as parameter and sort the data
            //var pizzas = db.Pizzas.ToList();
            //if(columnname == "pizzaid")
            //    pizzas = pizzas.OrderBy(p => p.Pizzaid).ToList();
            //if (columnname == "pizzaname")
            //    pizzas = pizzas.OrderBy(p => p.Pizzaname).ToList();
            //if (columnname == "description")
            //    pizzas = pizzas.OrderBy(p => p.Description).ToList();
            //if (columnname == "price")
            //    pizzas = pizzas.OrderBy(p => p.Price).ToList();

            var res = db.pizzas.AsQueryable().OrderBy(columnname);

            return res.ToList();
        }

        [HttpGet]
        [Route("filter")]
        public List<pizza> filter(string columnname)
        {
            var res = db.pizzas.AsQueryable().Where(columnname);
            return res.ToList();
        }

        [HttpPost]
        [Route("AddUser")]
        public IActionResult AddUser(Register ob)
        {
            db.Registers.Add(ob);
            var res = db.SaveChanges();
            if (res > 0)
            {
                return Ok(res);
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpPost]
        [Route("Login")]
        public IActionResult Login(Register ob)
        {
            
            var res = db.Registers.Where(c => c.uname == ob.uname && c.password == ob.password);
            if (res.Count() > 0)
            {
                return Ok(1);
            }
            else
            {
                return Ok(0);
            }
        }

        [HttpPost]
        [Route("Buy")]
        public IActionResult Buy(userorder ob)
        {
            Console.WriteLine("Buy API hit!");
            db.userorders.Add(ob);
            var res = db.SaveChanges();
            if (res > 0)
            {
                return Ok(res);
            }
            else
            {
                return BadRequest();
            }
        }
      


    }
}
