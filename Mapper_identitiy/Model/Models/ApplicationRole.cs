using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mapper_identitiy.Model.Models
{
    public class ApplicationRole : IdentityRole<int>
    {
       
        public ApplicationRole()
        {
        }


        public ApplicationRole(string roleName) : base(roleName)
        {

        }
    }
}

