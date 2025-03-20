using Microsoft.AspNetCore.Mvc;

using ViewsExample.Models;

namespace ViewsExample.Controllers
{
    public class HomeController : Controller
    {
        [Route("home")]
        [Route("/")]
        public IActionResult Index()
        {
            ViewData["appTitle"] = "Asp.Net Core Demo App";

            List<Person> people = new List<Person>()
            {
                new Person() { Name = "Scott", DateOfBirth = DateTime.Parse("1980-01-01") },
                new Person() { Name = "Bill", DateOfBirth = DateTime.Parse("1975-01-01") },
                new Person() { Name = "Steve", DateOfBirth = DateTime.Parse("1970-01-01") }
            };

            return View(people); //Views/Home/Index.cshtml
        }

        [Route("person-details/{name}")]
        public IActionResult Details(string? name)
        {
            if (name == null)
                return Content("Person name can't be null");

            List<Person> people = new List<Person>()
            {
                new Person() { Name = "Scott", DateOfBirth = DateTime.Parse("1980-01-01") },
                new Person() { Name = "Bill", DateOfBirth = DateTime.Parse("1975-01-01") },
                new Person() { Name = "Steve", DateOfBirth = DateTime.Parse("1970-01-01") }
            };

            Person? matchingPerson = people.Where(temp => temp.Name == name).FirstOrDefault();

            return View(matchingPerson); // Views/Home/Details.cshtml
        }

        [Route("person-with-product")]
        public IActionResult PersonWithProduct()
        {
            Person person = new Person() { Name = "Sara", Gender = Gender.Female, DateOfBirth = Convert.ToDateTime("2005-07-01") };

            Product product = new Product() { ProductId = 1, ProductName = "Air conditioner" };

            PersonAndProductWrapperModel personAndProductWrapperModel = new PersonAndProductWrapperModel()
            {
                PersonData = person,
                ProductData = product
            };

            return View(personAndProductWrapperModel);
        }

        [Route("home/all-products")]
        public IActionResult All()
        {
            return View();
        }
    }
}