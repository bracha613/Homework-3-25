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
            return View(new PeopleViewModel
            {
                People = db.GetAll()
            });
        }

        public IActionResult ShowAddForm()
        {
            return View();
        }

        public IActionResult AddPeople(List<Person> people)
        {
            var db = new PeopleDB(_connectionString);
            db.AddPeople(people);
            return Redirect("/");
        }

        public IActionResult DeletePeople(List<int> ids)
        {
            var db = new PeopleDB(_connectionString);
            db.DeletePeople(ids);
            return Redirect("/");
        }
    }
}
