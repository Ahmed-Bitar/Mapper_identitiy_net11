namespace Mapper_identitiy.Model.ModelsRespons
{
    public class LoginResponse
    {
        public string Token { get; set; }
        public DateTime ExpiresAt { get; set; }
        public string Email { get; set; }
        public IList<string> Roles { get; set; }

    }
}
