namespace SISTEMA_VENTAS.BLL.Interfaces;

public interface ICorreoService
{
    Task<bool> SendCorreo(string CorreoDestino, string Asunto, string Mensaje);
}
