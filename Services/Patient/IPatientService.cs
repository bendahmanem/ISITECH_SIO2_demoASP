using System;
using demoASP.Models;
namespace demoASP.Services;

public interface IPatientService
{
    Task<List<Patient>> GetAllPatientsAsync();
    Task<Patient?> GetPatientByIdAsync(int id);
    Task<Patient> CreatePatientAsync(Patient patient);
    Task<Patient?> UpdatePatientAsync(int id, Patient patient);
    Task<bool> DeletePatientAsync(int id);
    Task<bool> ExistAsync(int id);

    Task<List<Patient>> SearchPatients(string searchTerm);

}
