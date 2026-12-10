namespace Mapper_identitiy.Model.Models
{
    
    
    public class Patient : ApplicationUser
    {

        public string? HistoryOfIllness { get; set; }
        public int Age { get; set; }
        public string Adres { get; set; }



        public string DiseaseName { get; set; }
        public List<Doctor> Doctors { get; set; }
    

    }
}
