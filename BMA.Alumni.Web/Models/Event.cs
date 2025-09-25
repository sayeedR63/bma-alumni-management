using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace BMA.Alumni.Web.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public DateTime Date { get; set; }

        public string? Location { get; set; }

        public string? Description { get; set; }

        // Relationships
        public ICollection<EventRegistration> Registrations { get; set; } = new List<EventRegistration>();
    }
}