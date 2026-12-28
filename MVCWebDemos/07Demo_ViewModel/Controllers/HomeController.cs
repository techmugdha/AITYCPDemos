using _07Demo_ViewModel.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections;

namespace _07Demo_ViewModel.Controllers
{
    public class HomeController : Controller
    {
        List<Emp> emps = new List<Emp>() { 
            new Emp(){ Id = 11, Name="Tina", Address="Delhi"},
            new Emp(){ Id = 12, Name="Meena", Address="Mumbai"},
            new Emp(){ Id = 13, Name="Seema", Address="Solapur"},
            new Emp(){ Id = 14, Name="Kareena", Address="Kota"},
        };
        List<Customer> customers = new List<Customer>() { 
            new Customer(){ CId = 33, CName="Peter",BillAmount = 1122.33},
            new Customer(){ CId = 57, CName="Timothy",BillAmount = 7896.55}
        };

        public IActionResult Index()
        {
            CdacViewModel dac = new CdacViewModel() { allEmpsRecords= emps, allCustomerRecords= customers};
            return View(dac);// Model = CdacViewModel
        }

        public IActionResult Index3()
        {
            ArrayList arr = new ArrayList() { emps, customers };
            return View(arr);// Model = ArrayList
        }

        public IActionResult Index2()
        {
            //return View("Index",emps);
            return View(emps);
        }

        public IActionResult Index1()
        {
            List<string> fruits = new List<string>() { "Apple", "Orange", "Kiwi" };

            ViewBag.Fruits = fruits;

            return View();
        }
    }
}
