namespace Mapper_identitiy.Model.Models
{
   
    public enum ManegmentType
    {
        Director = 0,
        Secretary ,

        Finance 


    }


    public class HospitalAdmin : ApplicationUser
    {
        public ManegmentType Type { get; set; }
    }
}
