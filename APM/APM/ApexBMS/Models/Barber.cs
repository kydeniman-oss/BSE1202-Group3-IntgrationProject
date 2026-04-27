namespace ApexBMS.Models
{
    public class Barber
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Speciality { get; set; } = "";
        public bool IsAvailable { get; set; }
    }
}