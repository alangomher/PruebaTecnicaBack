namespace PruebaTecnica.Entities.DTOs
{
    public class LoginResponse
    {
        public string Token { get; set; } = null!;
        public Cliente Cliente { get; set; } = null!;
        public DateTime Expiration { get; set; }
    }
}
