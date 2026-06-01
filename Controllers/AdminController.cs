using CarRentalApp.Data;
using CarRentalApp.Filters;
using CarRentalApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace CarRentalApp.Controllers
{
    [CustomAuthorize("Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Cars()
        {
            var cars = _context.Cars.ToList();
            return View(cars);
        }

        [HttpGet]
        public IActionResult AddCar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddCar(Car car)
        {
            if (ModelState.IsValid)
            {
                _context.Cars.Add(car);
                _context.SaveChanges();
                return RedirectToAction("Cars");
            }
            return View(car);
        }

        public IActionResult DeleteCar(int id)
        {
            var car = _context.Cars.Find(id);
            if (car != null)
            {
                _context.Cars.Remove(car);
                _context.SaveChanges();
            }
            return RedirectToAction("Cars");
        }

        public IActionResult Rentals()
        {
            var rentals = _context.Rentals.Select(r => new {
                r.Id,
                CarMake = r.Car.Make,
                CarModel = r.Car.Model,
                r.User.FullName,
                r.StartDate,
                r.EndDate,
                r.TotalCost,
                r.Status
            }).ToList();

            ViewBag.Rentals = rentals;
            return View();
        }
    }
}
