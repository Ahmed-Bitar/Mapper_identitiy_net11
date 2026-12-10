
using Mapster;
using Mapper_identitiy.Model.Models;
using Mapper_identitiy.Model.ModelsRespons;

namespace Mapper_identitiy.Mapper
{
    public class AuthMapper : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<ApplicationUser, LoginResponse>()
                .Map(dest => dest.Email, src => src.Email);
        }
        
    }
}
