$(document).ready(function () {
  cargarRoles();
  setupPreviewImagen();
  configurarFormulario();
});

function cargarRoles() {
  $.ajax({
    url: "/Usuario/ListaRoles",
    type: "GET",
    dataType: "json",
    success: function (response) {
      const select = $("#selectRol");
      select.empty();
      select.append('<option value="">Seleccione un rol</option>');

      const roles = response.data || response;

      $.each(roles, function (index, rol) {
        select.append(
          $("<option></option>").attr("value", rol.idRol).text(rol.descripcion)
        );
      });

      console.log("✅ Roles cargados:", roles.length);
    },
    error: function (xhr) {
      console.error("❌ Error al cargar roles:", xhr);
      Swal.fire("Error", "No se pudieron cargar los roles", "error");
    },
  });
}

function setupPreviewImagen() {
  $("#inputFoto").on("change", function (e) {
    const file = e.target.files[0];
    if (file) {
      if (file.size > 2 * 1024 * 1024) {
        Swal.fire("Advertencia", "La imagen no debe superar 2MB", "warning");
        $(this).val("");
        return;
      }

      if (!file.type.startsWith("image/")) {
        Swal.fire("Advertencia", "Solo se permiten imágenes", "warning");
        $(this).val("");
        return;
      }

      const reader = new FileReader();
      reader.onload = function (e) {
        $("#previewFoto").attr("src", e.target.result);
      };
      reader.readAsDataURL(file);
      console.log("✅ Imagen cargada:", file.name);
    }
  });
}
function configurarFormulario() {
  $("#formCrearUsuario").on("submit", function (e) {
    e.preventDefault();
    e.stopPropagation();

    if (!this.checkValidity()) {
      $(this).addClass("was-validated");
      return;
    }

    const btnGuardar = $("#btnGuardar");
    const textoOriginal = btnGuardar.html();

    const modelo = {
      Nombre: $("#inputNombre").val().trim(),
      Correo: $("#inputCorreo").val().trim(),
      Telefono: $("#inputTelefono").val().trim(),
      IdRol: parseInt($("#selectRol").val()),
      EsActivo: $("#switchEstado").is(":checked") ? 1 : 0,
    };

    const formData = new FormData();
    formData.append("modelo", JSON.stringify(modelo));

    // Agregar foto
    const fotoInput = document.getElementById("inputFoto");
    if (fotoInput && fotoInput.files.length > 0) {
      formData.append("foto", fotoInput.files[0]);
    }

    // Deshabilitar botón
    btnGuardar
      .prop("disabled", true)
      .html('<i class="ri-loader-4-line ri-spin me-1"></i> Guardando...');

    $.ajax({
      url: "/Usuario/Crear",
      type: "POST",
      data: formData,
      processData: false,
      contentType: false,
      success: function (response) {
        if (response.estado === true) {
          Swal.fire({
            icon: "success",
            title: "¡Éxito!",
            text: "Usuario creado. Se envió correo con contraseña.",
            timer: 2500,
            showConfirmButton: false,
          }).then(() => {
            window.location.href = "/Usuario/Index";
          });
        } else {
          Swal.fire("Error", response.mensaje || "Error al crear", "error");
          btnGuardar.prop("disabled", false).html(textoOriginal);
        }
      },
      error: function (xhr) {
        console.error("❌ Error:", xhr.responseText);

        let mensaje = "Error al crear usuario";
        try {
          const err = xhr.responseJSON || JSON.parse(xhr.responseText);
          mensaje = err.mensaje || err.Mensaje || mensaje;
        } catch (e) {}

        Swal.fire("Error", mensaje, "error");
        btnGuardar.prop("disabled", false).html(textoOriginal);
      },
    });
  });
}
