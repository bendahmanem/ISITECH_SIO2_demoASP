using System;
using demoASP.Models;
using Microsoft.EntityFrameworkCore;

namespace demoASP.Services;

public class PatientService : IPatientService
{

    private readonly MedManagerContext _context;

    public PatientService(MedManagerContext context)
    {
        _context = context;
    }

    public async Task<Patient> CreatePatientAsync(Patient patient)
    {
        patient.DateCreation = DateTime.Now;
        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();
        return patient;
    }

    public async Task<bool> DeletePatientAsync(int id)
    {
        var patient = await _context.Patients.FindAsync(id);
        if (patient == null)
        {
            return false;
        }

        _context.Patients.Remove(patient);
        await _context.SaveChangesAsync();
        return true;
    }

    public Task<bool> ExistAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<List<Patient>> GetAllPatientsAsync()
    {
        return await _context.Patients
            .OrderBy(p => p.Nom)
            .ThenBy(p => p.Prenom)
            .ToListAsync();
    }

    public async Task<Patient?> GetPatientByIdAsync(int id)
    {
       return await _context.Patients.FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<Patient>> SearchPatients(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return await GetAllPatientsAsync();
        }

        var lowerSearchTerm = searchTerm.ToLower();
        
        return await _context.Patients
            .Where(p => p.Nom.ToLower().Contains(lowerSearchTerm) ||
                       p.Prenom.ToLower().Contains(lowerSearchTerm) ||
                       p.Email != null && p.Email.ToLower().Contains(lowerSearchTerm))
            .OrderBy(p => p.Nom)
            .ThenBy(p => p.Prenom)
            .ToListAsync();
    }

    public async Task<Patient?> UpdatePatientAsync(int id, Patient patient)
    {
        var existingPatient = await _context.Patients.FindAsync(id);
        if (existingPatient == null)
        {
            return null;
        }

        existingPatient.Nom = patient.Nom;
        existingPatient.Prenom = patient.Prenom;
        existingPatient.DateNaissance = patient.DateNaissance;
        existingPatient.Email = patient.Email;
        existingPatient.Telephone = patient.Telephone;

        await _context.SaveChangesAsync();
        return existingPatient;
    }
}
