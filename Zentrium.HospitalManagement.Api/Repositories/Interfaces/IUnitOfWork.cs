using System;
using System.Threading.Tasks;

namespace Zentrium.HospitalManagement.Api.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IHospitalRepository Hospitals { get; }
        IDepartmentRepository Departments { get; }
        IWardRepository Wards { get; }
        IPatientRepository Patients { get; }
        IDoctorRepository Doctors { get; }
        INurseRepository Nurses { get; }
        IReceptionistRepository Receptionists { get; }
        IStaffRepository Staff { get; }
        IUserRepository Users { get; }
        IVisitRepository Visits { get; }
        IVitalRepository Vitals { get; }
        IMedicalRecordRepository MedicalRecords { get; }
        IDiagnosisRepository Diagnoses { get; }
        IAppointmentRepository Appointments { get; }
        IHMORepository HMOs { get; }
        IPaymentRepository Payments { get; }
        IDescriptionRepository Descriptions { get; }

        Task<int> CompleteAsync();
    }
}
