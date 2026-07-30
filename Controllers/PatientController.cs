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

        // Post End Point
        [HttpPost]
        public IActionResult AddPatient(Patient patient)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = _service.AddPatient(patient);

            return Ok(result);
        }

        // Put End Point
        [HttpPut("{id}")]
        public IActionResult UpdatePatient(int id, Patient patient)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != patient.Id)
            {
                return BadRequest();
            }

            var result = _service.UpdatePatient(id, patient);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        // DELETE: api/patients/5
        [HttpDelete("{id}")]
        public IActionResult DeletePatient(int id)
        {
            var result = _service.DeletePatient(id);

            if (!result)
            {
                return NotFound();
            }

            return Ok(new
            {
                message = "Patient deleted successfully."
            });
        }
    }
}