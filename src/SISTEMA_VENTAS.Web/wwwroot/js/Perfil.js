$(document).ready(function () {
  cargarDatosUsuario();
  bindEvents();
  inicializarPasswordToggle();
});

function bindEvents() {
  // Guardar perfil
  $("#formPerfil").on("submit", function (e) {
    e.preventDefault();
    guardarPerfil();
  });

  // Cambiar contraseña
  $("#formCambiarClave").on("submit", function (e) {
    e.preventDefault();
    cambiarClave();
  });

  // Cambiar foto de perfil
  $("#profile-img-file-input").on("change", function (e) {
    previsualizarImagen(e);
  });
}

// ========================================
// CARGAR DATOS DEL USUARIO
// ========================================
function cargarDatosUsuario() {
  $.ajax({
    url: "/Home/ObtenerUsuarios",
    type: "GET",
    success: function (response) {
      if (response.estado) {
        const usuario = response.objeto;

        $("#txtIdUsuario").val(usuario.idUsuario);
        $("#txtNombre").val(usuario.nombre);
        $("#txtCorreo").val(usuario.correo);
        $("#txtTelefono").val(usuario.telefono || "");
        $("#txtIdRol").val(usuario.idRol);
        $("#txtRol").val(usuario.nombreRol);

        // Cargar foto de perfil
        if (usuario.urlFoto) {
          $("#imgFotoPerfil").attr("src", usuario.urlFoto);
        }
      } else {
        Swal.fire({
          icon: "error",
          title: "Error",
          text:
            response.mensaje || "No se pudieron cargar los datos del usuario",
        });
      }
    },
    error: function () {
      Swal.fire({
        icon: "error",
        title: "Error",
        text: "No se pudo conectar con el servidor",
      });
    },
  });
}

// ========================================
// GUARDAR PERFIL
// ========================================
function guardarPerfil() {
  const nombre = $("#txtNombre").val().trim();
  const telefono = $("#txtTelefono").val().trim();

  // Validaciones
  if (!nombre) {
    Swal.fire({
      icon: "warning",
      title: "Campo requerido",
      text: "El nombre es obligatorio",
    });
    $("#txtNombre").focus();
    return;
  }

  if (nombre.length < 3) {
    Swal.fire({
      icon: "warning",
      title: "Nombre muy corto",
      text: "El nombre debe tener al menos 3 caracteres",
    });
    $("#txtNombre").focus();
    return;
  }

  // Preparar datos
  const modelo = {
    IdUsuario: parseInt($("#txtIdUsuario").val()),
    Nombre: nombre,
    Correo: $("#txtCorreo").val(),
    Telefono: telefono || null,
    IdRol: parseInt($("#txtIdRol").val()),
    EsActivo: 1,
  };

  // Deshabilitar botón
  const btnGuardar = $("#btnGuardarPerfil");
  const textoOriginal = btnGuardar.html();
  btnGuardar.prop("disabled", true);
  btnGuardar.html(
    '<span class="spinner-border spinner-border-sm me-2"></span>Guardando...'
  );

  // Enviar petición
  $.ajax({
    url: "/Usuario/GuardarPerfil",
    type: "POST",
    contentType: "application/json",
    data: JSON.stringify(modelo),
    success: function (response) {
      if (response.estado) {
        Swal.fire({
          icon: "success",
          title: "¡Perfil actualizado!",
          text: "Tus datos han sido guardados correctamente",
          showConfirmButton: false,
          timer: 2000,
        });
      } else {
        Swal.fire({
          icon: "error",
          title: "Error",
          text: response.mensaje || "No se pudo actualizar el perfil",
        });
      }

      // Restaurar botón
      btnGuardar.prop("disabled", false);
      btnGuardar.html(textoOriginal);
    },
    error: function () {
      Swal.fire({
        icon: "error",
        title: "Error",
        text: "No se pudo conectar con el servidor",
      });

      // Restaurar botón
      btnGuardar.prop("disabled", false);
      btnGuardar.html(textoOriginal);
    },
  });
}

// ========================================
// CAMBIAR CONTRASEÑA
// ========================================
function cambiarClave() {
  const claveActual = $("#txtClaveActual").val();
  const claveNueva = $("#txtClaveNueva").val();
  const claveConfirmar = $("#txtClaveConfirmar").val();

  // Validaciones
  if (!claveActual) {
    Swal.fire({
      icon: "warning",
      title: "Campo requerido",
      text: "Ingrese su contraseña actual",
    });
    $("#txtClaveActual").focus();
    return;
  }

  if (!claveNueva) {
    Swal.fire({
      icon: "warning",
      title: "Campo requerido",
      text: "Ingrese su nueva contraseña",
    });
    $("#txtClaveNueva").focus();
    return;
  }

  if (claveNueva.length < 6) {
    Swal.fire({
      icon: "warning",
      title: "Contraseña muy corta",
      text: "La contraseña debe tener al menos 6 caracteres",
    });
    $("#txtClaveNueva").focus();
    return;
  }

  if (!claveConfirmar) {
    Swal.fire({
      icon: "warning",
      title: "Campo requerido",
      text: "Confirme su nueva contraseña",
    });
    $("#txtClaveConfirmar").focus();
    return;
  }

  if (claveNueva !== claveConfirmar) {
    Swal.fire({
      icon: "error",
      title: "Las contraseñas no coinciden",
      text: "La nueva contraseña y su confirmación deben ser iguales",
    });
    $("#txtClaveConfirmar").focus();
    return;
  }

  if (claveActual === claveNueva) {
    Swal.fire({
      icon: "warning",
      title: "Contraseña repetida",
      text: "La nueva contraseña debe ser diferente a la actual",
    });
    $("#txtClaveNueva").focus();
    return;
  }

  // Preparar datos
  const modelo = {
    ClaveActual: claveActual,
    ClaveNueva: claveNueva,
  };

  // Deshabilitar botón
  const btnCambiar = $("#btnCambiarClave");
  const textoOriginal = btnCambiar.html();
  btnCambiar.prop("disabled", true);
  btnCambiar.html(
    '<span class="spinner-border spinner-border-sm me-2"></span>Cambiando...'
  );

  // Enviar petición
  $.ajax({
    url: "/Home/CambiarClave",
    type: "POST",
    contentType: "application/json",
    data: JSON.stringify(modelo),
    success: function (response) {
      if (response.estado) {
        Swal.fire({
          icon: "success",
          title: "¡Contraseña actualizada!",
          html: "Tu contraseña ha sido cambiada correctamente.<br>Serás redirigido al inicio de sesión...",
          showConfirmButton: false,
          timer: 3000,
        }).then(() => {
          // Redirigir al login
          window.location.href = "/Auth/Login";
        });
      } else {
        Swal.fire({
          icon: "error",
          title: "Error",
          text:
            response.mensaje ||
            "No se pudo cambiar la contraseña. Verifica tu contraseña actual.",
        });

        // Restaurar botón
        btnCambiar.prop("disabled", false);
        btnCambiar.html(textoOriginal);
      }
    },
    error: function () {
      Swal.fire({
        icon: "error",
        title: "Error",
        text: "No se pudo conectar con el servidor",
      });

      // Restaurar botón
      btnCambiar.prop("disabled", false);
      btnCambiar.html(textoOriginal);
    },
  });
}

// ========================================
// PREVISUALIZAR IMAGEN
// ========================================
function previsualizarImagen(e) {
  const file = e.target.files[0];

  if (file) {
    // Validar tipo de archivo
    if (!file.type.match("image.*")) {
      Swal.fire({
        icon: "error",
        title: "Archivo inválido",
        text: "Por favor seleccione una imagen válida",
      });
      return;
    }

    // Validar tamaño (máximo 5MB)
    if (file.size > 5 * 1024 * 1024) {
      Swal.fire({
        icon: "error",
        title: "Archivo muy grande",
        text: "La imagen no debe superar los 5MB",
      });
      return;
    }

    // Previsualizar
    const reader = new FileReader();
    reader.onload = function (e) {
      $("#imgFotoPerfil").attr("src", e.target.result);
    };
    reader.readAsDataURL(file);

    // TODO: Aquí podrías implementar la subida de la imagen al servidor
    Swal.fire({
      icon: "info",
      title: "Función en desarrollo",
      text: "La funcionalidad de subir foto estará disponible próximamente",
    });
  }
}

// ========================================
// TOGGLE PASSWORD VISIBILITY
// ========================================
function inicializarPasswordToggle() {
  $(".password-addon").on("click", function () {
    const input = $(this).siblings(".password-input");
    const icon = $(this).find("i");

    if (input.attr("type") === "password") {
      input.attr("type", "text");
      icon.removeClass("ri-eye-fill").addClass("ri-eye-off-fill");
    } else {
      input.attr("type", "password");
      icon.removeClass("ri-eye-off-fill").addClass("ri-eye-fill");
    }
  });
}
