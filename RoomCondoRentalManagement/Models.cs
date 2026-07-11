using System;

namespace RoomCondoRentalManagement
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class Room
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; }
        public string RoomType { get; set; } // Room, Studio Condo, 1-Bed Condo, etc.
        public int Floor { get; set; }
        public decimal Price { get; set; }
        public string Status { get; set; } // Available, Occupied, Maintenance
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class Tenant
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName => $"{FirstName} {LastName}";
        public string Phone { get; set; }
        public string IdentityCard { get; set; }
        public string Email { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class Rental
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public int TenantId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Deposit { get; set; }
        public decimal MonthlyRent { get; set; }
        public string Status { get; set; } // Active, Terminated, Expired
        public DateTime CreatedAt { get; set; }

        // Joined properties
        public string RoomNumber { get; set; }
        public string TenantName { get; set; }
    }

    public class Payment
    {
        public int Id { get; set; }
        public int RentalId { get; set; }
        public string BillingMonth { get; set; } // e.g. "2026-07"
        public decimal ElectricityCost { get; set; }
        public decimal WaterCost { get; set; }
        public decimal RentAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string PaymentMethod { get; set; }
        public string Status { get; set; } // Paid, Unpaid
        public DateTime CreatedAt { get; set; }

        // Joined properties
        public string RoomNumber { get; set; }
        public string TenantName { get; set; }
    }
}
