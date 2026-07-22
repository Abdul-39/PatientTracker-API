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
                    DoctorName = p.Doctor.Name
                })
                .FirstOrDefaultAsync();
        }
    }
}