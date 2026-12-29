using System.ComponentModel.DataAnnotations;

namespace PatientCare.Models.ViewModels
{
    public class PatientVM
    {
        public int PatientId { get; set; }

        [Required, StringLength(50), Display(Name = "Patient Name")]
        public string PatientName { get; set; } = default!;

        [Required, DataType(DataType.Date), Display(Name = "Date of Birth")]
        public DateTime? DateOfBirth { get; set; }

        [Range(0, 100000000), Display(Name = "Total Cost")]
        public decimal TotalCost { get; set; }

        [Required, StringLength(20)]
        public string Phone { get; set; } = default!;

        public string? Image { get; set; }

        [Display(Name = "Picture")]
        public IFormFile? ImageFile { get; set; }

        [Display(Name = "Admitted")]
        public bool IsAdmitted { get; set; }

        public List<int> TestList { get; set; } = new List<int>();
    }
}
