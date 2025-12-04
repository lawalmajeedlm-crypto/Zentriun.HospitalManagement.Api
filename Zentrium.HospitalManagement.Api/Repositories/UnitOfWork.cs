using Zentrium.HospitalManagement.Api.Interfaces;

namespace Zentrium.HospitalManagement.Api.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(
            ApplicationDbContext context,
            IHospitalRepository hospitalRepository,
            IDepartmentRepository departmentRepository,
            IWardRepository wardRepository,
            IPatientRepository patientRepository,
            IDoctorRepository doctorRepository,
            INurseRepository nurseRepository,
            IReceptionistRepository receptionistRepository,
            IStaffRepository staffRepository,
            IUserRepository userRepository,
            IVisitRepository visitRepository,
            IVitalRepository vitalRepository,
            IMedicalRecordRepository medicalRecordRepository,
            IDiagnosisRepository diagnosisRepository,
            IAppointmentRepository appointmentRepository,
            IHMORepository hmoRepository,
            IPaymentRepository paymentRepository,
            IDescriptionRepository descriptionRepository
        )
        {
            _context = context;
            Hospitals = hospitalRepository;
            Departments = departmentRepository;
            Wards = wardRepository;
            Patients = patientRepository;
            Doctors = doctorRepository;
            Nurses = nurseRepository;
            Receptionists = receptionistRepository;
            Staff = staffRepository;
            Users = userRepository;
            Visits = visitRepository;
            Vitals = vitalRepository;
            MedicalRecords = medicalRecordRepository;
            Diagnoses = diagnosisRepository;
            Appointments = appointmentRepository;
            HMOs = hmoRepository;
            Payments = paymentRepository;
            Descriptions = descriptionRepository;
        }

        public IHospitalRepository Hospitals { get; }
        public IDepartmentRepository Departments { get; }
        public IWardRepository Wards { get; }
        public IPatientRepository Patients { get; }
        public IDoctorRepository Doctors { get; }
        public INurseRepository Nurses { get; }
        public IReceptionistRepository Receptionists { get; }
        public IStaffRepository Staff { get; }
        public IUserRepository Users { get; }
        public IVisitRepository Visits { get; }
        public IVitalRepository Vitals { get; }
        public IMedicalRecordRepository MedicalRecords { get; }
        public IDiagnosisRepository Diagnoses { get; }
        public IAppointmentRepository Appointments { get; }
        public IHMORepository HMOs { get; }
        public IPaymentRepository Payments { get; }
        public IDescriptionRepository Descriptions { get; }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
