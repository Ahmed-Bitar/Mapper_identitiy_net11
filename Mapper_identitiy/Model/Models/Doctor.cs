namespace Mapper_identitiy.Model.Models
{
    public enum DoctorSpecialty
    {
        GeneralPractitioner,
        Cardiologist,
        Dermatologist,
        Neurologist,
        Orthopedic,
        Pediatrician,
        Gynecologist,
        Psychiatrist,
        Surgeon,
        Endocrinologist,
        Urologist,
        ENTDoctor,
        Ophthalmologist,
        Rheumatologist,
        Pathologist,
        Oncologist,
        Anesthesiologist,
        Radiologist,
        FamilyMedicine,
        InternalMedicine,
        Geriatrics
    }

    public class Doctor : ApplicationUser
    {
        public DoctorSpecialty Specialty { get; set; }
        public int Salery { get; set; }
        public int PatientID { get; set; }

        public string ConditionJoind { get; set; }
        public DateTimeOffset JoindedTime { get; set; }
        public List<Patient> Patients { get; set; } = [];
       
    }
}
