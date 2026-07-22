using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatientTrackerAPI.Models;
using PatientTrackerAPI.Services;

namespace PatientTrackerAPI.Controllers
{
    [Route("api/Patients")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly PatientService _service;

        public PatientController(PatientService service)
        {
            _service = service;
        }

        // GET: api/patient
        [HttpGet]
        public async Task<ActionResult> GetPatients()
        {
            var patients = await _service.GetPatients();

            return Ok(patients);
        }

        // GET: api/patient/1
        [HttpGet("{id}")]
        public async Task<ActionResult> GetPatient(int id)
        {
            var patient = await _service.GetPatient(id);

            if (patient == null)
                return NotFound();

            return Ok(patient);
        }
    }
}