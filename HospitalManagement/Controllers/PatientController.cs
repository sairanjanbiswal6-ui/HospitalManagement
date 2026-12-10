using Microsoft.AspNetCore.Mvc;
using HospitalManagement.Data;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Authorization;

namespace HospitalManagement.Controllers
{
    [Authorize]
    public class PatientController : Controller
    {
        private readonly HospitalDbContext _context;
        
        public PatientController(HospitalDbContext context)
        {
            _context = context;
        }

        //Add the Index action method to retrieve and display the list of patients
        public IActionResult Index()
        {
            var patients = _context.Patients.ToList();
            return View(patients);
        }
        //Add the Create action methods to display the form and handle form submission
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Patient patient)
        {
            _context.Patients.Add(patient);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        //Add the Edit action methods to display the form and handle form submission

        public IActionResult Edit(int id)
        {
            var patient = _context.Patients.Find(id);
            if (patient == null)
            {
                return NotFound();
            }
            return View(patient);
        }
        [HttpPost]
        public IActionResult Edit(Patient patient)
        {
            _context.Patients.Update(patient);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        //Add the Delete action methods to display the confirmation page and handle deletion
        public IActionResult Delete(int id)
        {
            var patient = _context.Patients.Find(id);
            return View(patient);
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(Patient patient)
        {
            _context.Patients.Remove(patient);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
