using System.Security.Cryptography;
using System.Text;

namespace DealerSystem.Services
{
    public class PasswordService
    {
        public string Hash(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        public bool Verificar(string password, string hash)
        {
            return Hash(password) == hash;
        }
    }
}