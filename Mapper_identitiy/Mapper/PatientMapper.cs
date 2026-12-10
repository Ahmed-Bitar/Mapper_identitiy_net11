using Mapper_identitiy.Model.Models;
using Mapper_identitiy.Model.ModelsRespons;
using Mapster;

namespace Mapper_identitiy.Mapper
{
    public class PatientMapper
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Patient, PatientRespons>();
            config.NewConfig<PatientRespons, Patient>();
        }
    }
}
