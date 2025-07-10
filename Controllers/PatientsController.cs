using Ex_1.Models;
using Ex_1.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Ex_1.Controllers
{
    public class PatientsController : Controller
    {
        private readonly PatientDbContext db;
        private readonly IWebHostEnvironment he;
        public PatientsController(PatientDbContext db, IWebHostEnvironment he)
        {
            this.db = db;
            this.he = he;
        }
        public async Task<IActionResult> Index()
        {
            var patient = await db.Patients.Include(x => x.PatientTests).ThenInclude(y => y.Test).OrderByDescending(x => x.PatientId).ToListAsync();
            return View(patient);
        }
        public IActionResult Aggregation()
        {
            var patients = db.Patients.ToList();
            ViewBag.Count = db.Patients.Count();
            ViewBag.Max = db.Patients.Max(e => e.TotalCost);
            ViewBag.Min = db.Patients.Min(e => e.TotalCost);
            ViewBag.Sum = db.Patients.Sum(e => e.TotalCost);
            ViewBag.Avg = db.Patients.Average(e => e.TotalCost);

            return View(patients);
        }

        public IActionResult AddNewTests(int? id)
        {
            ViewBag.tests = new SelectList(db.Tests, "TestId", "TestName", id.ToString() ?? "");
            return PartialView("_AddNewTests");
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(PatientVM patientVM, int[] testId)
        {
            if (ModelState.IsValid)
            {
                Patient patient = new Patient()
                {
                    PatientName = patientVM.PatientName,
                    DateOfBirth = patientVM.DateOfBirth,
                    TotalCost=patientVM.TotalCost,
                    Phone = patientVM.Phone,
                    IsAdmitted = patientVM.IsAdmitted
                };
                //for Image
                var file = patientVM.ImageFile;
                string webroot = he.WebRootPath;
                string folder = "Images";
                string fileName = DateTime.Now.Ticks.ToString() + "_" + Path.GetExtension(file.FileName);
                string fileSave = Path.Combine(webroot, folder, fileName);

                if (file != null)
                {
                    using (var stream = new FileStream(fileSave, FileMode.Create))
                    {
                        patientVM.ImageFile.CopyTo(stream);
                        patient.Image = "/" + folder + "/" + fileName;
                    }
                }

                //Skills
                foreach (var item in testId)
                {
                    PatientTest patientTest = new PatientTest()
                    {
                        Patient = patient,
                        PatientId = patient.PatientId,
                        TestId = item
                    };
                    db.PatientTests.Add(patientTest);
                }
                await db.SaveChangesAsync();
                return RedirectToAction("Index");

            }
            return View();
        }

        public async Task<IActionResult> Edit(int? id)
        {
            var patient = await db.Patients.FirstOrDefaultAsync(x => x.PatientId == id);
            PatientVM patientVM = new PatientVM()
            {
                PatientId = patient.PatientId,
                PatientName = patient.PatientName,
                TotalCost = patient.TotalCost,
                DateOfBirth = patient.DateOfBirth,
                Phone = patient.Phone,
                Image = patient.Image,
                IsAdmitted = patient.IsAdmitted
            };

            //Test
            var existTest = db.PatientTests.Where(x => x.PatientId == id).ToList();
            foreach (var item in existTest)
            {
                patientVM.TestList.Add(item.TestId);
            }
            return View(patientVM);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PatientVM patientVM, int[] testId)
        {
            if (ModelState.IsValid)
            {
                Patient patient = new Patient()
                {
                    PatientId = patientVM.PatientId,
                    PatientName = patientVM.PatientName,
                    DateOfBirth = patientVM.DateOfBirth,

                    TotalCost = patientVM.TotalCost,
                    Phone = patientVM.Phone,
                    IsAdmitted = patientVM.IsAdmitted
                };

                var file = patientVM.ImageFile;
                var oldPic = patientVM.Image;
                if (file != null)
                {
                    string webroot = he.WebRootPath;
                    string folder = "Images";
                    string imgFileName = Path.GetFileName(patientVM.ImageFile.FileName);
                    string fileSave = Path.Combine(webroot, folder, imgFileName);
                    using (var stream = new FileStream(fileSave, FileMode.Create))
                    {
                        patientVM.ImageFile.CopyTo(stream);
                        patient.Image = "/" + folder + "/" + imgFileName;
                    }
                }
                else
                {
                    patient.Image = oldPic;
                }
                //test
                var existTest = db.PatientTests.Where(x => x.PatientId == patient.PatientId).ToList();
                foreach (var item in existTest)
                {
                    db.PatientTests.Remove(item);
                }

                //add
                foreach (var item in testId)
                {
                    PatientTest patientTest = new PatientTest()
                    {
                        PatientId = patient.PatientId,
                        TestId = item
                    };
                    db.PatientTests.Add(patientTest);
                }
                db.Update(patient);
                await db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(patientVM);
        }
        public async Task<IActionResult> Delete(int? id)
        {
            var patient = await db.Patients.FirstOrDefaultAsync(x => x.PatientId == id);
            var existingTest = db.PatientTests.Where(x => x.PatientId == id).ToList();
            foreach (var item in existingTest)
            {
                db.PatientTests.Remove(item);
            }
             db.Remove(patient);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

    }
}
