namespace EventApp.Models
{
    public class Events
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public DateTime Date { get; set; }

        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
    }

}
    



