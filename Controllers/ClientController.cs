using CarRentalApp.Data;
using CarRentalApp.Filters;
using CarRentalApp.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Security.Claims;

namespace CarRentalApp.Controllers
{
    [CustomAuthorize("Client")]
    public class ClientController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClientController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Book(int id)
        {
            var car = _context.Cars.Find(id);
            if (car == null || !car.IsAvailable)
                return NotFound();

            return View(car);
        }

        [HttpPost]
        public IActionResult Book(int carId, DateTime startDate, DateTime endDate)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var car = _context.Cars.Find(carId);

            if (car != null && car.IsAvailable)
            {
                var days = (endDate - startDate).Days;
                if (days <= 0) days = 1;

                var rental = new Rental
                {
                    UserId = userId,
                    CarId = carId,
                    StartDate = startDate,
                    EndDate = endDate,
                    TotalCost = car.DailyRate * days,
                    Status = "Active"
                };

                car.IsAvailable = false;
                
                _context.Rentals.Add(rental);
                _context.SaveChanges();

                return RedirectToAction("MyRentals");
            }

            return RedirectToAction("Index", "Home");
        }

        public IActionResult MyRentals()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var rentals = _context.Rentals
                .Where(r => r.UserId == userId)
                .Select(r => new {
                    r.Id,
                    CarMake = r.Car.Make,
                    CarModel = r.Car.Model,
                    r.StartDate,
                    r.EndDate,
                    r.TotalCost,
                    r.Status
                })
                .ToList();

            ViewBag.Rentals = rentals;
            return View();
        }
    }
}
