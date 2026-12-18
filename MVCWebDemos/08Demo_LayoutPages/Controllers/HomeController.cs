using _08Demo_LayoutPages.Models;
using _09Demo_TagHelpers.Models;
using Microsoft.AspNetCore.Mvc;

namespace _08Demo_LayoutPages.Controllers
{
    public class HomeController : Controller
    {
        List<Product> products = new List<Product>() {
                new Product(){Id=1, Name="HDD",Description="Sandisk 1TB" , Price=5000, ImageUrl="~/images/HDD.png" },
                new Product(){ Id=2, Name="Laptop", Description="Asus ZenBook", Price = 80000, ImageUrl="~/images/laptop.png"},
                new Product(){ Id=3, Name="Mobile", Description="iPhone 17 Pro Max", Price = 200000, ImageUrl="~/images/Mobile.png"},
            };
        public IActionResult Index()
        {
            ViewBag.Title = "Home";
            return View();
        }
        public IActionResult About()
        {
            ViewBag.Title = "About";
            return View();
        }
        public IActionResult Contact()
        {
            ViewBag.Title = "Contact";
            return View();
        }

        public IActionResult GetEmpData()
        {
            List<Emp> emps = new List<Emp>() {
                new Emp(){ Id = 11, Name = "Peter Bishop", Address="Other Universe"},
                 new Emp(){ Id = 12, Name = "Walter Bishop", Address="Our Universe"},
                  new Emp(){ Id = 13, Name = "Olivia Dumnam", Address="University"},
            };
            return View(emps);
        }
        public IActionResult GetProducts()
        {
            return View(products);
        }

        public IActionResult ShowProduct(int id)
        {
            var product = products.Find(p => p.Id == id);

            ProductViewModel vm = new ProductViewModel() { 
                Product = product,
                CategoryName = "Electronics",
                isInStock = true,
                Message = "New Years offer:  Grab 50% discount!"
            };
            return View(vm);
        }

        public IActionResult GetNewUserDetails(NewUser newuser)//Model Binder
        {
            return View(newuser);
        }
    }
}
