using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;



namespace demo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "ActiveFinanceOnly")]//This will allow user with status 'active' and department 'finance'
    //[Authorize(Policy = "p1")]
    //[Authorize(Policy = "p2")]
    public class EmpsController : ControllerBase
    {
        // GET: api/<EmpsController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            //ControllerContext.HttpContext.User.Claims.ToList().ForEach(c => Console.WriteLine($"Claim Type: {c.Type}, Claim Value: {c.Value}"));
            return new string[] { "value1", "value2" };
        }

        // GET api/<EmpsController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<EmpsController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<EmpsController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<EmpsController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
