namespace SISTEMA_VENTAS.BLL.Interfaces;

public interface ICloudinaryService
{
    Task<(string url, string publicId)> SubirImagenUsuario(Stream imagen, string nombreArchivo);
    Task<(string url, string publicId)> SubirImagenProducto(Stream imagen, string nombreArchivo);
    Task<(string url, string publicId)> SubirImagenLogo(Stream imagen, string nombreArchivo);
    Task<bool> EliminarImagen(string publicId);
}
