using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace BMA.Alumni.Web.Models
{
    public class Payment
    {
        public int Id { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        [Required, StringLength(50)]
        public string PaymentType { get; set; } = "Membership Fee"; // e.g. Fee, Donation

        // Foreign Key
        public int AlumniId { get; set; }
        public Alumni Alumni { get; set; } = null!;
    }
}