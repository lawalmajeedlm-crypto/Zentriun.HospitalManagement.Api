using Microsoft.AspNetCore.Mvc;
using Zentrium.HospitalManagement.Api.Interfaces;

namespace Zentrium.HospitalManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public DoctorController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Doctor>>> GetAllDoctors()
        {
            var doctors = await _unitOfWork.Doctors.GetAllAsync();
            return Ok(doctors);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Doctor>> GetDoctor(Guid id) 
        {
            var doctor = await _unitOfWork.Doctors.GetDoctorWithDetailsAsync(id);
            if (doctor == null)
                return NotFound();

            return Ok(doctor);
        }

        [HttpPost]
        public async Task<ActionResult<Doctor>> CreateDoctor(Doctor doctor)
        {
            await _unitOfWork.Doctors.AddAsync(doctor);
            await _unitOfWork.CompleteAsync();
            return CreatedAtAction(nameof(GetDoctor), new { id = doctor.Id }, doctor);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDoctor(Guid id, Doctor doctor)
        {
            if (id != doctor.Id)
                return BadRequest();

            await _unitOfWork.Doctors.UpdateAsync(doctor);
            await _unitOfWork.CompleteAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDoctor(Guid id)
        {
            var doctor = await _unitOfWork.Doctors.GetByIdAsync(id);
            if (doctor == null)
                return NotFound();

            await _unitOfWork.Doctors.DeleteAsync(doctor);
            await _unitOfWork.CompleteAsync();
            return NoContent();
        }

        [HttpGet("search/{keyword}")]
        public async Task<ActionResult<IEnumerable<Doctor>>> SearchDoctors(string keyword)
        {
            var doctors = await _unitOfWork.Doctors.SearchDoctorsAsync(keyword);
            return Ok(doctors);
        }

        [HttpGet("department/{departmentId}")]
        public async Task<ActionResult<IEnumerable<Doctor>>> GetDoctorsByDepartment(Guid departmentId)
        {
            var doctors = await _unitOfWork.Doctors.GetDoctorsByDepartmentIdAsync(departmentId);
            return Ok(doctors);
        }

        [HttpGet("hospital/{hospitalId}")]
        public async Task<ActionResult<IEnumerable<Doctor>>> GetDoctorsByHospital(Guid hospitalId)
        {
            var doctors = await _unitOfWork.Doctors.GetDoctorsByHospitalIdAsync(hospitalId);
            return Ok(doctors);
        }

        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<Doctor>>> GetActiveDoctors()
        {
            var doctors = await _unitOfWork.Doctors.GetActiveDoctorsAsync();
            return Ok(doctors);
        }
    }
}
