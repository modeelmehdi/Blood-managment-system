using System.ComponentModel.DataAnnotations;

namespace WebApplication4.Models
{
    public class BloodRequest
    {
        [Key]
        public int RequestId { get; set; }

        public string PatientName { get; set; } = "";

        public string BloodGroup { get; set; } = "";

        public int Units { get; set; }
    }
}