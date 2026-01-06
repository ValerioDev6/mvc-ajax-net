let dropzoneFoto;

$(document).ready(function () {
  cargarRoles();
  inicializarDropzone();
  configurarFormulario();
});

// ✅ Cargar roles y seleccionar el rol actual
function cargarRoles() {
  $.ajax({
    url: "/Usuario/ListaRoles",
    type: "GET",
    dataType: "json",
    success: function (response) {
      const select = $("#selectRol");
      const rolActual = select.data("rol-actual"); // Rol del usuario actual

      select.empty();
      select.append('<option value="">Seleccione un rol</option>');

      const roles = response.data || response;

      $.each(roles, function (index, rol) {
        const option = $("<option></option>")
          .attr("value", rol.idRol)
          .text(rol.descripcion);

        // ✅ Seleccionar el rol actual
        if (rol.idRol == rolActual) {
          option.attr("selected", "selected");
        }

        select.append(option);
      });

      console.log("✅ Roles cargados:", roles.length);
    },
    error: function (xhr) {
      console.error("❌ Error al cargar roles:", xhr);
      Swal.fire("Error", "No se pudieron cargar los roles", "error");
    },
  });
}

// ✅ Inicializar Dropzone para cambiar foto
function inicializarDropzone() {
  Dropzone.autoDiscover = false;

  dropzoneFoto = new Dropzone("#dropzoneFoto", {
    url: "#", // No se usa porque lo manejamos manualmente
    autoProcessQueue: false,
    maxFiles: 1,
    maxFilesize: 2, // 2MB
    acceptedFiles: "image/jpeg,image/png,image/jpg,image/gif",
    addRemoveLinks: true,
    dictDefaultMessage: "Suelta una nueva imagen o haz click para cambiar",
    dictRemoveFile: "Eliminar",
    dictFileTooBig:
      "La imagen es muy grande ({{filesize}}MB). Máximo: {{maxFilesize}}MB",
    dictInvalidFileType: "Solo se permiten imágenes",

    init: function () {
      this.on("addedfile", function (file) {
        if (this.files.length > 1) {
          this.removeFile(this.files[0]);
        }

        // ✅ Convertir imagen a Base64
        const reader = new FileReader();
        reader.onload = function (e) {
          $("#fotoBase64").val(e.target.result);
          console.log("✅ Nueva foto cargada:", file.name);
        };
        reader.readAsDataURL(file);
      });

      this.on("removedfile", function () {
        $("#fotoBase64").val("");
        console.log("🗑️ Foto eliminada");
      });
    },
  });
}

// ✅ Configurar formulario de edición
function configurarFormulario() {
  $("#formEditarUsuario").on("submit", function (e) {
    e.preventDefault();
    e.stopPropagation();

    if (!this.checkValidity()) {
      $(this).addClass("was-validated");
      return;
    }

    const btnActualizar = $("#btnActualizar");
    const textoOriginal = btnActualizar.html();

    // ✅ Construir modelo con todos los datos del formulario
    const modelo = {
      IdUsuario: parseInt($("input[name='IdUsuario']").val()),
      Nombre: $("input[name='Nombre']").val().trim(),
      Correo: $("input[name='Correo']").val().trim(),
      Telefono: $("input[name='Telefono']").val().trim(),
      IdRol: parseInt($("select[name='IdRol']").val()),
      EsActivo: $("#switchEstado").is(":checked") ? 1 : 0,
      UrlFoto: $("input[name='UrlFotoActual']").val(), // Mantener URL actual
    };

    const formData = new FormData();
    formData.append("modelo", JSON.stringify(modelo));

    // ✅ Agregar nueva foto solo si se seleccionó una
    if (dropzoneFoto.files.length > 0) {
      formData.append("foto", dropzoneFoto.files[0]);
      console.log("📸 Nueva foto adjunta");
    }

    // Deshabilitar botón
    btnActualizar
      .prop("disabled", true)
      .html('<i class="ri-loader-4-line ri-spin me-1"></i> Actualizando...');

    $.ajax({
      url: "/Usuario/Editar",
      type: "PUT",
      data: formData,
      processData: false,
      contentType: false,
      success: function (response) {
        if (response.estado === true) {
          Swal.fire({
            icon: "success",
            title: "¡Éxito!",
            text: "Usuario actualizado correctamente",
            timer: 2000,
            showConfirmButton: false,
          }).then(() => {
            window.location.href = "/Usuario/Index";
          });
        } else {
          Swal.fire(
            "Error",
            response.mensaje || "Error al actualizar",
            "error"
          );
          btnActualizar.prop("disabled", false).html(textoOriginal);
        }
      },
      error: function (xhr) {
        console.error("❌ Error:", xhr.responseText);

        let mensaje = "Error al actualizar usuario";
        try {
          const err = xhr.responseJSON || JSON.parse(xhr.responseText);
          mensaje = err.mensaje || err.Mensaje || mensaje;
        } catch (e) {}

        Swal.fire("Error", mensaje, "error");
        btnActualizar.prop("disabled", false).html(textoOriginal);
      },
    });
  });
}
