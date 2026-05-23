namespace Road_Assistance.Models
{
    public class Request
    {
        public int Id { get; set; }
        public string CustomerUsername { get; set; }
        public string Name { get; set; }
        public string ContactNo { get; set; }
        public string Location { get; set; }
        public string VehicleType { get; set; }
        public string VehicleIssue { get; set; }
        public string Status { get; set; }
        public string CreatedAt { get; set; }
    }
}