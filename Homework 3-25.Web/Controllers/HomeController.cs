using System.Diagnostics;
using Homework_3_25.Data;
using Homework_3_25.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Homework_3_25.Web.Controllers
{
    public class HomeController : Controller
    {
        private string _connectionString = @"Data Source=.\sqlexpress;Initial Catalog=PeopleList;Integrated Security=true;TrustServerCertificate=true;";

        public IActionResult Index()
        {
            var db = new PeopleDB(_connectionString);
            var vm = new PeopleViewModel() { People = db.GetAll() };
            if (TempData["message"] != null)
            {
                vm.Message = (string)TempData["message"];

            }
            return View(vm);
        }

        public IActionResult ShowAddForm()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddPeople(List<Person> people)
        {
            var db = new PeopleDB(_connectionString);
            db.AddPeople(people);
            TempData["message"] = "People added successfully";
            return Redirect("/");
        }

        [HttpPost]
        public IActionResult DeletePeople(List<int> ids)
        {
            var db = new PeopleDB(_connectionString);
            db.DeletePeople(ids);

            return Redirect("/");
        }
    }
}
