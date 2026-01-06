$(document).ready(function () {
  console.log("Login.js cargado correctamente"); // ← Agrega esto para verificar
  bindEvents();
  $("#Correo").focus();
});

function bindEvents() {
  // Enviar formulario con Enter
  $("#formLogin").on("submit", function (e) {
    e.preventDefault();
    console.log("Formulario interceptado"); // ← Verifica que se ejecute
    iniciarSesion();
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

function iniciarSesion() {
  console.log("Iniciando sesión..."); // ← Verifica que llegue aquí

  const correo = $("#Correo").val().trim();
  const clave = $("#Clave").val();
  const mantenerSesion = $("#MantenerSession").is(":checked");

  // Validaciones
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

  if (!clave) {
    Swal.fire({
      icon: "warning",
      title: "Campo requerido",
      text: "Ingrese su contraseña",
    });
    $("#Clave").focus();
    return;
  }

  // Deshabilitar botón y mostrar loading
  const btnLogin = $("#btnLogin");
  const textoOriginal = btnLogin.html();
  btnLogin.prop("disabled", true);
  btnLogin.html(
    '<span class="spinner-border spinner-border-sm me-2" role="status"></span>Iniciando...'
  );

  // Enviar formulario por AJAX
  $.ajax({
    url: "/Auth/Login",
    type: "POST",
    data: {
      Correo: correo,
      Clave: clave,
      MantenerSession: mantenerSesion,
    },
    success: function (response) {
      console.log("Respuesta recibida:", response); // ← Debug

      if (response.success) {
        Swal.fire({
          icon: "success",
          title: "¡Bienvenido!",
          text: response.mensaje,
          showConfirmButton: false,
          timer: 1500,
        }).then(() => {
          window.location.href = response.redirectUrl;
        });
      } else {
        Swal.fire({
          icon: "error",
          title: "Error de autenticación",
          text: response.mensaje,
          confirmButtonText: "Intentar de nuevo",
        });

        // Restaurar botón
        btnLogin.prop("disabled", false);
        btnLogin.html(textoOriginal);
      }
    },
    error: function (xhr, status, error) {
      console.error("Error AJAX:", xhr.responseText); // ← Debug

      Swal.fire({
        icon: "error",
        title: "Error de conexión",
        text: "No se pudo conectar con el servidor. Intente nuevamente.",
        confirmButtonText: "Aceptar",
      });

      // Restaurar botón
      btnLogin.prop("disabled", false);
      btnLogin.html(textoOriginal);
    },
  });
}
