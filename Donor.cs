using System.ComponentModel.DataAnnotations;

namespace WebApplication4.Models
{
    public class Donor
    {
        [Key]
        public int DonorId { get; set; }

        public string Name { get; set; } = "";

        public string BloodGroup { get; set; } = "";

        public string Phone { get; set; } = "";
    }
}