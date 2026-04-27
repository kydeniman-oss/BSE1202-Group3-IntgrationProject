using System;

namespace ApexBMS.Models
{
    public class WalkInRecord
    {
        public int Id { get; set; }
        public string ClientName { get; set; } = "";
        public Barber Barber { get; set; } = new Barber();
        public Service Service { get; set; } = new Service();
        public DateTime RegisteredAt { get; set; }
        public int QueueNumber { get; set; }
        public string Type { get; set; } = "Walk-in";
    }
}