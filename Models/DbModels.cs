using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace PatientCare.Models
{
    public class Test
    {
        public int TestId { get; set; }
        [Required, StringLength(50), Display(Name = "Test Name")]
        public string TestName { get; set; } = default!;
        public virtual ICollection<PatientTest> PatientTests { get; set; } = new List<PatientTest>();

    }
    public class Patient
    {
        public int PatientId { get; set; }
        [Required, StringLength(50), Display(Name = "Patient Name")]
        public string PatientName { get; set; } = default!;
        [Required, Column(TypeName = "date"), DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime DateOfBirth { get; set; } = default!;
        [Required, Column(TypeName = "money")]
        public decimal TotalCost { get; set; }
        public string Phone { get; set; } = default!;
        public string Image { get; set; } = default!;
        public bool IsAdmitted { get; set; }

        //nev
        public virtual ICollection<PatientTest> PatientTests { get; set; } = new List<PatientTest>();

    }
    public class PatientTest
    {
        public int PatientTestId { get; set; }
        [ForeignKey("Test")]
        public int TestId { get; set; }
        [ForeignKey("Patient")]
        public int PatientId { get; set; }

        //nev
        public virtual Patient? Patient { get; set; } = default!;
        public virtual Test? Test { get; set; } = default!;

    }
    public class PatientDbContext : DbContext
    {
        public PatientDbContext(DbContextOptions<PatientDbContext> options) : base(options)
        {

        }
        public DbSet<Patient> Patients { get; set; } = default!;
        public DbSet<Test> Tests { get; set; } = default!;
        public DbSet<PatientTest> PatientTests { get; set; } = default!;

        public void InsertTest(Test t)
        {
            SqlParameter tName = new SqlParameter("@TestName", t.TestName);
            this.Database.ExecuteSqlRaw("EXEC sp_InsertTest @TestName", tName);
        }
    }
}
