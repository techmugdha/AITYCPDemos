using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPISever.Data;
using WebAPISever.Models;

namespace WebAPISever.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors(policyName:"AllowAll")]
    public class ProductsDataController : ControllerBase
    {
        private readonly MmpContext _dbContext = new MmpContext();
        //public ProductsDataController(MmpContext context)
        //{
        //    _dbContext = context;
        //}

        [HttpGet("categories")] // Get : api/ProductsData/categories
        public ActionResult<IEnumerable<Category>> GetCategories()
        {
            var allCategories = _dbContext.Categories.ToList();
            return Ok(allCategories);
        }

        [HttpGet("products/{id}")] // GET: api/ProductsData/products/1
        public ActionResult<IEnumerable<Product>> GetProducts(int id)
        {
            var allPRoducts = _dbContext.Products.Where(p=> p.CategoryId == id);
            return Ok(allPRoducts);
        }

        // Below action method created for - to demo deployemnt of dotnet app over Azure portal.
        // Since Database configuration is paid, we are returning collection mannually for simple testing purpose.
        // when we integrate this URL with react you can atleast test GET request. 

        [HttpGet("categories1")] // Get : api/ProductsData/categories
        public ActionResult<IEnumerable<Category>> GetCategories1()
        {
            return new List<Category>() { new Category() { CategoryId = 1, CategoryName = "Electronics", CategoryImage = "/images/electonics.webp", Products = [] }, new Category() { CategoryId = 2, CategoryName = "Cloths", CategoryImage = "/images/cloths.webp", Products = [] } };
        }
    }
}
