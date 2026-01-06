$(document).ready(function () {
  bindEvents();
  $("#Correo").focus();
});

function bindEvents() {
  // Enviar formulario
  $("#formReestablecer").on("submit", function (e) {
    e.preventDefault();
    reestablecerClave();
  });

  // Validación en tiempo real
  $("#Correo").on("blur", function () {
    validarEmail($(this).val());
  });
}

function validarEmail(email) {
  const regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

  if (!regex.test(email) && email !== "") {
    Swal.fire({
      icon: "warning",
      title: "Correo inválido",
      text: "Por favor ingrese un correo electrónico válido",
      toast: true,
      position: "top-end",
      showConfirmButton: false,
      timer: 3000,
    });
    return false;
  }
  return true;
}

function reestablecerClave() {
  const correo = $("#Correo").val().trim();

  // Validación
  if (!correo) {
    Swal.fire({
      icon: "warning",
      title: "Campo requerido",
      text: "Ingrese su correo electrónico",
    });
    $("#Correo").focus();
    return;
  }

  if (!validarEmail(correo)) {
    $("#Correo").focus();
    return;
  }

  // Deshabilitar botón y mostrar loading
  const btnReestablecer = $("#btnReestablecer");
  const textoOriginal = btnReestablecer.html();
  btnReestablecer.prop("disabled", true);
  btnReestablecer.html(
    '<span class="spinner-border spinner-border-sm me-2" role="status"></span>Enviando...'
  );

  // Enviar por AJAX
  $.ajax({
    url: "/Auth/ReestablecerClave",
    type: "POST",
    data: {
      Correo: correo,
    },
    success: function (response) {
      if (response.success) {
        Swal.fire({
          icon: "success",
          title: "¡Contraseña enviada!",
          html: response.mensaje,
          confirmButtonText: "Ir a iniciar sesión",
        }).then(() => {
          window.location.href = "/Auth/Login";
        });
      } else {
        Swal.fire({
          icon: "error",
          title: "Error",
          text: response.mensaje,
          confirmButtonText: "Intentar de nuevo",
        });

        // Restaurar botón
        btnReestablecer.prop("disabled", false);
        btnReestablecer.html(textoOriginal);
      }
    },
    error: function (xhr, status, error) {
      Swal.fire({
        icon: "error",
        title: "Error de conexión",
        text: "No se pudo conectar con el servidor. Intente nuevamente.",
        confirmButtonText: "Aceptar",
      });

      // Restaurar botón
      btnReestablecer.prop("disabled", false);
      btnReestablecer.html(textoOriginal);
    },
  });
}
