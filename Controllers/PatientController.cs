using demoASP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using demoASP.Services;

namespace demoASP.Controllers
{
    public class PatientController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IPatientService _patientService;
        
        public PatientController(IConfiguration configuration, IPatientService patientService)
        {
            _configuration = configuration;
            _patientService = patientService;
        }

        // GET: PatientController
        public async Task<ActionResult> Index(string searchTerm = "")
        {
            // Depuis la configuration afficher le nombre max de patients par page
            var someVal = _configuration["MedManagerSettings:MaxPatientsPerPage"];
            ViewData["MaxPatientsPerPage"] = someVal;
            
            var patients = string.IsNullOrWhiteSpace(searchTerm) 
                ? await _patientService.GetAllPatientsAsync()
                : await _patientService.SearchPatients(searchTerm);
            
            ViewData["SearchTerm"] = searchTerm;
            
            return View(patients);
        }

        // GET: Patient/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Patient/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Patient patient)
        {
            if (ModelState.IsValid)
            {
                await _patientService.CreatePatientAsync(patient);
                return RedirectToAction(nameof(Index));
            }
            return View(patient);
        }

        // GET: Patient/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            var patient = await _patientService.GetPatientByIdAsync(id);
            if (patient == null)
            {
                return NotFound();
            }
            return View(patient);
        }

        // POST: Patient/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, Patient patient)
        {
            if (id != patient.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                var updatedPatient = await _patientService.UpdatePatientAsync(id, patient);
                if (updatedPatient == null)
                {
                    return NotFound();
                }
                return RedirectToAction(nameof(Index));
            }
            return View(patient);
        }

        // GET: Patient/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            var patient = await _patientService.GetPatientByIdAsync(id);
            if (patient == null)
            {
                return NotFound();
            }
            return View(patient);
        }

        // POST: Patient/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            var result = await _patientService.DeletePatientAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return RedirectToAction(nameof(Index));
        }

    }
}
