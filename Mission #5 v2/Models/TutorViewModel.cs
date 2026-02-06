using System.ComponentModel.DataAnnotations;

namespace Mission__5_v2.Models
{
    public class TutorViewModel
    {
        [Required(ErrorMessage = "Enter number of hours")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Hours must be a positive number")]
        public double Hours { get; set; }

        [Display(Name = "Rate (per hour)")]
        public decimal HourlyRate { get; set; }

        [Display(Name = "Total")]
        public decimal Total { get; set; }
    }
}
