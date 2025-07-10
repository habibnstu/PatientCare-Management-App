using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Ex_1.Models.ViewModels
{
    public class PatientVM
    {
        public int PatientId { get; set; }
        [Required, StringLength(50), Display(Name = "Patientl Name")]
        public string PatientName { get; set; } = default!;
        [Required, Column(TypeName = "date"), DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime DateOfBirth { get; set; } = default!;
        [Required, Column(TypeName = "money")]
        public decimal TotalCost { get; set; }
        public string Phone { get; set; } = default!;
        public string? Image { get; set; } = default!;
        public IFormFile ImageFile { get; set; } = default!;
        public bool IsAdmitted { get; set; }
        public List<int> TestList { get; set; } = new List<int>();
    }
}
