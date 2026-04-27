using System;

namespace ApexBMS.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public string ClientName { get; set; } = "";
        public string ClientEmail { get; set; } = "";
        public Barber Barber { get; set; } = new Barber();
        public Service Service { get; set; } = new Service();
        public DateTime AppointmentTime { get; set; }
        public string Reference { get; set; } = "";
        public string Type { get; set; } = "Booking";
    }
}