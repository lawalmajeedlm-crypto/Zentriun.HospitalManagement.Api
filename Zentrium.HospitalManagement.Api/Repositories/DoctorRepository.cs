using Zentrium.HospitalManagement.Api.Interfaces;

namespace Zentrium.HospitalManagement.Api.Repositories
{
    public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
    {
        private readonly ApplicationDbContext _context;

        public DoctorRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Doctor>> SearchDoctorsAsync(string keyword)
        {
            return await _context.Doctors
                .Where(d => d.FirstName.Contains(keyword)
                         || d.LastName.Contains(keyword)
                         || d.Specialization.Contains(keyword))
                .Include(d => d.Department)
                .Include(d => d.Hospital)
                .ToListAsync();
        }

        public async Task<Doctor> GetDoctorWithDetailsAsync(Guid doctorId)
        {
            return await _context.Doctors
                .Include(d => d.Department)
                .Include(d => d.Hospital)
                .Include(d => d.Patients)
                .Include(d => d.Appointments)
                .FirstOrDefaultAsync(d => d.Id == doctorId);
        }

        public async Task<IEnumerable<Doctor>> GetDoctorsByDepartmentIdAsync(Guid departmentId)
        {
            return await _context.Doctors
                .Where(d => d.DepartmentId == departmentId)
                .Include(d => d.Department)
                .Include(d => d.Hospital)
                .ToListAsync();
        }

        public async Task<IEnumerable<Doctor>> GetDoctorsByHospitalIdAsync(Guid hospitalId)
        {
            return await _context.Doctors
                .Where(d => d.HospitalId == hospitalId)
                .Include(d => d.Department)
                .Include(d => d.Hospital)
                .ToListAsync();
        }

        public async Task<IEnumerable<Doctor>> GetActiveDoctorsAsync()
        {
            return await _context.Doctors
                .Where(d => d.IsActive)
                .Include(d => d.Department)
                .Include(d => d.Hospital)
                .ToListAsync();
        }

        public async Task<bool> DoctorExistsAsync(string email)
        {
            return await _context.Doctors.AnyAsync(d => d.Email == email);
        }
    }
}
