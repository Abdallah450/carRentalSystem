using System;

namespace CarRentalApp.Models
{
    public class Rental
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public int CarId { get; set; }
        public Car Car { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalCost { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Active, Completed, Cancelled
    }
}
