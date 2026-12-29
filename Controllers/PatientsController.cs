using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PatientCare.Models;
using PatientCare.Models.ViewModels;
using PatientCare.Utility;

namespace PatientCare.Controllers
{
    public class PatientsController : Controller
    {
        private readonly PatientDbContext db;
        private readonly IWebHostEnvironment env;

        public PatientsController(PatientDbContext db, IWebHostEnvironment env)
        {
            this.db = db;
            this.env = env;
        }

        public async Task<IActionResult> Index()
        {
            var patients = await db.Patients
                .Include(p => p.PatientTests).ThenInclude(pt => pt.Test)
                .OrderByDescending(p => p.PatientId)
                .ToListAsync();
            return View(patients);
        }

        public async Task<IActionResult> Aggregation()
        {
            var patients = await db.Patients.OrderBy(p => p.PatientName).ToListAsync();
            var costs = patients.Select(p => p.TotalCost).ToList();

            ViewBag.Count = costs.Count;
            ViewBag.Max = costs.DefaultIfEmpty().Max();
            ViewBag.Min = costs.DefaultIfEmpty().Min();
            ViewBag.Sum = costs.Sum();
            ViewBag.Avg = costs.DefaultIfEmpty().Average();

            return View(patients);
        }

        public async Task<IActionResult> AddNewTests()
        {
            await LoadTestsAsync();
            return PartialView("_AddNewTests", (int?)null);
        }

        public async Task<IActionResult> Create()
        {
            await LoadTestsAsync();
            return View(new PatientVM { DateOfBirth = null });
        }

        [HttpPost]
        public async Task<IActionResult> Create(PatientVM patientVM, int[] testId)
        {
            CheckImage(patientVM);
            if (!ModelState.IsValid) return await FormAsync(patientVM, testId);

            var patient = new Patient { Image = "" };
            CopyValues(patientVM, patient);
            if (patientVM.ImageFile != null)
            {
                patient.Image = await ImageUpload.SaveAsync(patientVM.ImageFile, env.WebRootPath);
            }
            foreach (var id in await ExistingTestsAsync(testId))
            {
                patient.PatientTests.Add(new PatientTest { TestId = id });
            }

            db.Patients.Add(patient);
            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var patient = await db.Patients
                .Include(p => p.PatientTests)
                .FirstOrDefaultAsync(p => p.PatientId == id);
            if (patient == null) return NotFound();

            await LoadTestsAsync();
            return View(new PatientVM
            {
                PatientId = patient.PatientId,
                PatientName = patient.PatientName,
                TotalCost = patient.TotalCost,
                DateOfBirth = patient.DateOfBirth,
                Phone = patient.Phone,
                Image = patient.Image,
                IsAdmitted = patient.IsAdmitted,
                TestList = patient.PatientTests.Select(t => t.TestId).ToList()
            });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(PatientVM patientVM, int[] testId)
        {
            var patient = await db.Patients
                .Include(p => p.PatientTests)
                .FirstOrDefaultAsync(p => p.PatientId == patientVM.PatientId);
            if (patient == null) return NotFound();

            // The stored picture path comes from the database, not from the form.
            patientVM.Image = patient.Image;
            CheckImage(patientVM);
            if (!ModelState.IsValid) return await FormAsync(patientVM, testId);

            CopyValues(patientVM, patient);
            if (patientVM.ImageFile != null)
            {
                patient.Image = await ImageUpload.SaveAsync(patientVM.ImageFile, env.WebRootPath);
            }

            db.PatientTests.RemoveRange(patient.PatientTests);
            foreach (var id in await ExistingTestsAsync(testId))
            {
                db.PatientTests.Add(new PatientTest { PatientId = patient.PatientId, TestId = id });
            }

            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var patient = await db.Patients.FindAsync(id);
            if (patient == null) return NotFound();

            // Linked PatientTests rows are removed by the cascade rule.
            db.Patients.Remove(patient);
            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadTestsAsync()
        {
            var tests = await db.Tests.OrderBy(t => t.TestName).ToListAsync();
            ViewBag.Tests = tests.Select(t => new SelectListItem(t.TestName, t.TestId.ToString())).ToList();
        }

        private async Task<IActionResult> FormAsync(PatientVM patientVM, int[] testId)
        {
            await LoadTestsAsync();
            patientVM.TestList = testId.ToList();
            return View(patientVM);
        }

        // Keeps each chosen test once and ignores ids that are not in the database.
        private Task<List<int>> ExistingTestsAsync(int[] testId) =>
            db.Tests.Where(t => testId.Contains(t.TestId)).Select(t => t.TestId).ToListAsync();

        private void CheckImage(PatientVM patientVM)
        {
            if (patientVM.ImageFile != null && !ImageUpload.IsValid(patientVM.ImageFile))
            {
                ModelState.AddModelError(nameof(PatientVM.ImageFile), ImageUpload.Rule);
            }
        }

        private static void CopyValues(PatientVM source, Patient target)
        {
            target.PatientName = source.PatientName;
            target.DateOfBirth = source.DateOfBirth!.Value;
            target.TotalCost = source.TotalCost;
            target.Phone = source.Phone;
            target.IsAdmitted = source.IsAdmitted;
        }
    }
}
