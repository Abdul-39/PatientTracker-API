using Microsoft.EntityFrameworkCore;
using PatientTrackerAPI.DTOs;
using PatientTrackerAPI.Models;

namespace PatientTrackerAPI.Services
{
    public class PatientService
    {
        private readonly HospitalContext _context;

        public PatientService(HospitalContext context)
        {
            _context = context;
        }

        // Get All Patients
        public async Task<List<PatientDto>> GetPatients()
        {
            return await _context.Patients
                .Include(p => p.Doctor)
                .Select(p => new PatientDto
                {
                    PatientId = p.Id,
                    Name = p.Name,
                    Age = p.Age,
                    Gender = p.Gender,
                    Contact = p.Contact,
                    DoctorId = p.DoctorId,
                    DoctorName = p.Doctor.Name
                })
                .ToListAsync();
        }

        // Get Patient by Id
        public async Task<PatientDto?> GetPatient(int id)
        {
            return await _context.Patients
                .Include(p => p.Doctor)
                .Where(p => p.Id == id)
                .Select(p => new PatientDto
                {
                    PatientId = p.Id,
                    Name = p.Name,
                    Age = p.Age,
                    Gender = p.Gender,
                    Contact = p.Contact,
                    DoctorId = p.DoctorId,
                    DoctorName = p.Doctor.Name
                })
                .FirstOrDefaultAsync();
        }
        // Add Patient Method
        public Patient AddPatient(Patient patient)
        {
            _context.Patients.Add(patient);

            _context.SaveChanges();

            return patient;
        }

        // Update Pateint Method

        public Patient? UpdatePatient(int id, Patient patient)
        {
            var existingPatient = _context.Patients.Find(id);

            if (existingPatient == null)
                return null;

            existingPatient.Name = patient.Name;
            existingPatient.Age = patient.Age;
            existingPatient.Gender = patient.Gender;
            existingPatient.Contact = patient.Contact;
            existingPatient.DoctorId = patient.DoctorId;

            _context.SaveChanges();

            return existingPatient;
        }

        // Delete Patient
        public bool DeletePatient(int id)
        {
            var patient = _context.Patients.Find(id);

            if (patient == null)
                return false;

            _context.Patients.Remove(patient);

            _context.SaveChanges();

            return true;
        }


    }
}