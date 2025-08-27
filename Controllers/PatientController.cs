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

    }
}
