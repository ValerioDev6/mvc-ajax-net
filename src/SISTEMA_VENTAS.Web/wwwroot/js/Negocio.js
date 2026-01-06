$(document).ready(function () {
  cargarDatosNegocio();
  setupPreviewLogo();
  configurarFormulario();
});

function cargarDatosNegocio() {
  $.ajax({
    url: "/Negocio/Obtener",
    type: "GET",
    success: function (response) {
      if (response.estado) {
        const negocio = response.objeto;

        $("input[name='NumeroDocumento']").val(negocio.numeroDocumento);
        $("input[name='Nombre']").val(negocio.nombre);
        $("input[name='Correo']").val(negocio.correo);
        $("input[name='Direccion']").val(negocio.direccion);
        $("input[name='Telefono']").val(negocio.telefono);
        $("input[name='PorcentajeImpuesto']").val(negocio.porcentajeImpuesto);
        $("input[name='SimboloMoneda']").val(negocio.simboloMoneda);

        if (negocio.urlLogo) {
          $("#previewLogo").attr("src", negocio.urlLogo);
        }
      }
    },
    error: function (xhr) {
      console.error("Error:", xhr);
      Swal.fire("Error", "No se pudieron cargar los datos", "error");
    },
  });
}

function setupPreviewLogo() {
  $("#inputLogo").on("change", function (e) {
    const file = e.target.files[0];
    if (file) {
      if (file.size > 2 * 1024 * 1024) {
        Swal.fire("Advertencia", "El logo no debe superar 2MB", "warning");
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
        $("#previewLogo").attr("src", e.target.result);
      };
      reader.readAsDataURL(file);
    }
  });
}

function configurarFormulario() {
  $("#formNegocio").on("submit", function (e) {
    e.preventDefault();

    if (!this.checkValidity()) {
      $(this).addClass("was-validated");
      return;
    }

    const btnGuardar = $("#btnGuardar");
    const textoOriginal = btnGuardar.html();

    const modelo = {
      IdNegocio: 1,
      NumeroDocumento: $("input[name='NumeroDocumento']").val().trim(),
      Nombre: $("input[name='Nombre']").val().trim(),
      Correo: $("input[name='Correo']").val().trim(),
      Direccion: $("input[name='Direccion']").val().trim(),
      Telefono: $("input[name='Telefono']").val().trim(),
      PorcentajeImpuesto: parseFloat(
        $("input[name='PorcentajeImpuesto']").val()
      ),
      SimboloMoneda: $("input[name='SimboloMoneda']").val().trim(),
    };

    const formData = new FormData();
    formData.append("modelo", JSON.stringify(modelo));

    const logoInput = document.getElementById("inputLogo");
    if (logoInput && logoInput.files.length > 0) {
      formData.append("logo", logoInput.files[0]);
    }

    btnGuardar
      .prop("disabled", true)
      .html('<i class="ri-loader-4-line ri-spin me-1"></i> Guardando...');

    $.ajax({
      url: "/Negocio/GuardarCambios",
      type: "POST",
      data: formData,
      processData: false,
      contentType: false,
      success: function (response) {
        if (response.estado === true) {
          Swal.fire({
            icon: "success",
            title: "¡Éxito!",
            text: "Información actualizada correctamente",
            timer: 2000,
            showConfirmButton: false,
          });
        } else {
          Swal.fire("Error", response.mensaje || "Error al guardar", "error");
        }
        btnGuardar.prop("disabled", false).html(textoOriginal);
      },
      error: function (xhr) {
        console.error("Error:", xhr.responseText);

        let mensaje = "Error al guardar cambios";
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
