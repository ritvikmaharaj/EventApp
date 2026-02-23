using System.ComponentModel.DataAnnotations;

namespace EventApp.Models
{
    public class Registration
    {
        public int Id { get; set; }
      
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        public string Email { get; set; }

        public int EventsId { get; set; } 

        public Events? Events { get; set; }
    }
}
