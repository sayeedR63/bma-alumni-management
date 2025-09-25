using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BMA.Alumni.Web.Models
{
    public class EventRegistration
    {
        public int Id { get; set; }

        public int AlumniId { get; set; }
        public Alumni Alumni { get; set; } = null!;

        public int EventId { get; set; }
        public Event Event { get; set; } = null!;

        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    }
}