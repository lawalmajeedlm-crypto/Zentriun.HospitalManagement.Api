namespace Zentrium.HospitalManagement.Api.Interfaces
{
    public interface IDoctorRepository : IGenericRepository<Doctor>
    {
        Task<IEnumerable<Doctor>> SearchDoctorsAsync(string keyword);
        Task<Doctor> GetDoctorWithDetailsAsync(Guid doctorId);
        Task<IEnumerable<Doctor>> GetDoctorsByDepartmentIdAsync(Guid departmentId);
        Task<IEnumerable<Doctor>> GetDoctorsByHospitalIdAsync(Guid hospitalId);
        Task<IEnumerable<Doctor>> GetActiveDoctorsAsync();
        Task<bool> DoctorExistsAsync(string email);
    }
}
