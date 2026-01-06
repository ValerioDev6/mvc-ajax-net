namespace SISTEMA_VENTAS.BLL.Interfaces;

public interface IUtilityService
{
    string GenerateKey();
    string ConvertSha256(string text);
}
