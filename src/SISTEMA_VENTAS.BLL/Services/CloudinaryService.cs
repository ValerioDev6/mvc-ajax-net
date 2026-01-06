using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using SISTEMA_VENTAS.BLL.Interfaces;
using SISTEMA_VENTAS.DAL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.BLL.Services;

public class CloudinaryService : ICloudinaryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly Cloudinary _cloudinary;
    private readonly string _carpetaUsuario;
    private readonly string _carpetaProducto;
    private readonly string _carpetaLogo;

    public CloudinaryService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        var configs = _unitOfWork
            .Configuracion.ConsultAsync(c => c.Recurso == "Cloudinary")
            .Result.ToList();

        var cloudName = configs.FirstOrDefault(c => c.Propiedad == "cloud_name")?.Valor;
        var apiKey = configs.FirstOrDefault(c => c.Propiedad == "api_key")?.Valor;
        var apiSecret = configs.FirstOrDefault(c => c.Propiedad == "api_secret")?.Valor;

        _carpetaUsuario =
            configs.FirstOrDefault(c => c.Propiedad == "carpeta_usuario")?.Valor ?? "usuarios";
        _carpetaProducto =
            configs.FirstOrDefault(c => c.Propiedad == "carpeta_producto")?.Valor ?? "productos";
        _carpetaLogo = configs.FirstOrDefault(c => c.Propiedad == "carpeta_logo")?.Valor ?? "logos";

        var account = new Account(cloudName, apiKey, apiSecret);
        _cloudinary = new Cloudinary(account);
        _cloudinary.Api.Secure = true;
    }

    // Modifica el servicio
    public async Task<(string url, string publicId)> SubirImagenUsuario(
        Stream imagen,
        string nombreArchivo
    )
    {
        return await SubirImagen(imagen, nombreArchivo, _carpetaUsuario);
    }

    public async Task<(string url, string publicId)> SubirImagenProducto(
        Stream imagen,
        string nombreArchivo
    )
    {
        return await SubirImagen(imagen, nombreArchivo, _carpetaProducto);
    }

    public async Task<(string url, string publicId)> SubirImagenLogo(
        Stream imagen,
        string nombreArchivo
    )
    {
        return await SubirImagen(imagen, nombreArchivo, _carpetaLogo);
    }

    private async Task<(string url, string publicId)> SubirImagen(
        Stream imagen,
        string nombreArchivo,
        string carpeta
    )
    {
        var uploadParams = new ImageUploadParams()
        {
            File = new FileDescription(nombreArchivo, imagen),
            Folder = $"net-master/{carpeta}",
            PublicId = Path.GetFileNameWithoutExtension(nombreArchivo),
            Overwrite = true,
            Transformation = new Transformation().Quality("auto").FetchFormat("auto"),
        };

        var uploadResult = await _cloudinary.UploadAsync(uploadParams);

        if (uploadResult.StatusCode == System.Net.HttpStatusCode.OK)
        {
            // RETORNA TANTO LA URL COMO EL PUBLIC_ID
            return (uploadResult.SecureUrl.ToString(), uploadResult.PublicId);
        }

        throw new Exception($"Error al subir imagen: {uploadResult.Error?.Message}");
    }

    public async Task<bool> EliminarImagen(string publicId)
    {
        var deleteParams = new DeletionParams(publicId);
        var result = await _cloudinary.DestroyAsync(deleteParams);
        return result.Result == "ok";
    }
}
