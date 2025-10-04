namespace Disaster_Alleviation_Foundation.Models
{
    public class CreateIncident
    {
        public string Title { get; set; }
        public string Location { get; set; }
        public DateTime DateOccurred { get; set; }

        public string Severity { get; set; }

        public string Description { get; set; }

    }
}
