using System.ComponentModel.DataAnnotations;

namespace Part_1_CMCS.Models
{
    public class Claim
    {
        [Key]
        public int ClaimId { get; set; }
        public string Lecturer { get; set; }
        public string Month { get; set; }
        public int HoursWorked { get; set; }
        public decimal HourlyRate { get; set; }
        public decimal TotalAmount => HoursWorked * HourlyRate;
        public string Status { get; set; } = "Submitted";
    }
}

