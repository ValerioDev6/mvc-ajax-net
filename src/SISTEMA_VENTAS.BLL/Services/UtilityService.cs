using System.Security.Cryptography;
using System.Text;
using SISTEMA_VENTAS.BLL.Interfaces;
using SISTEMA_VENTAS.DAL.Implementation;

namespace SISTEMA_VENTAS.BLL.Services;

public class UtilityService : IUtilityService
{
    public string GenerateKey()
    {
        var clave = Guid.NewGuid().ToString("N").Substring(0, 6);
        return clave;
    }

    public string ConvertSha256(string text)
    {
        var streamBuilder = new StringBuilder();

        using (var hash = SHA256.Create())
        {
            var encoding = Encoding.UTF8;
            var result = hash.ComputeHash(encoding.GetBytes(text));

            foreach (var b in result)
            {
                streamBuilder.Append(b.ToString("x2"));
            }
        }

        return streamBuilder.ToString();
    }
}
