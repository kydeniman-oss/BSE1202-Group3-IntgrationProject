using System;
using System.Collections.Generic;
using ApexBMS.Models;

namespace ApexBMS.Data
{
    public static class DataStore
    {
        public static List<Barber> Barbers = new List<Barber>
        {
            new Barber { Id=1, Name="Denis", Speciality="Cuts · Fades · Beard",    IsAvailable=true },
            new Barber { Id=2, Name="Sam",   Speciality="Cuts · Shaves · Styling", IsAvailable=true },
            new Barber { Id=3, Name="Paul",  Speciality="Fades · Trims · Beard",   IsAvailable=true }
        };

        public static List<Service> Services = new List<Service>
        {
            new Service { Id=1, Name="Haircut",     Price=10000, Duration=30 },
            new Service { Id=2, Name="Beard Trim",  Price=5000,  Duration=20 },
            new Service { Id=3, Name="Shave",       Price=7000,  Duration=25 },
            new Service { Id=4, Name="Cut + Beard", Price=14000, Duration=50 }
        };

        public static List<User> Users = new List<User>
        {
            new User { Id=1, FullName="Test User", Email="test@email.com", Password="1234" }
        };

        public static List<Booking> Bookings = new List<Booking>();
        public static List<WalkInRecord> WalkInRecords = new List<WalkInRecord>();
        public static int QueueCounter = 0;
        public static User? LoggedInUser = null;
        public static string ManagerPassword = "manager123";
        public static string OwnerPassword = "owner123";

        public static string GenerateRef()
        {
            return "APX-2026-" + (Bookings.Count + 1).ToString("D4");
        }

        public static bool IsSlotTaken(int barberId, DateTime time)
        {
            foreach (var b in Bookings)
                if (b.Barber.Id == barberId && b.AppointmentTime == time)
                    return true;
            return false;
        }

        public static int GetTotalRevenue()
        {
            int total = 0;
            foreach (var b in Bookings) total += b.Service.Price;
            foreach (var w in WalkInRecords) total += w.Service.Price;
            return total;
        }
    }
}