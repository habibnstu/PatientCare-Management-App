using PatientCare.Models;

namespace PatientCare.Data
{
    public static class SampleData
    {
        private static readonly string[] Tests =
        {
            "Complete Blood Count", "Blood Sugar", "Lipid Profile", "Urine Routine",
            "Chest X-Ray", "ECG", "Ultrasonogram", "Thyroid Profile"
        };

        // Adds the sample tests only when the table is empty.
        public static void AddTests(PatientDbContext db)
        {
            if (db.Tests.Any()) return;
            db.Tests.AddRange(Tests.Select(name => new Test { TestName = name }));
            db.SaveChanges();
        }
    }
}
