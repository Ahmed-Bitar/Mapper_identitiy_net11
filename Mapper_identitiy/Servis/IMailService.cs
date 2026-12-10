using Microsoft.AspNetCore.Mvc;

namespace Mapper_identitiy.Servis
{
    public interface IMailService
    {
        Task<IActionResult> SendingTask(int id);
    }
}