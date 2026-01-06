let tablaData;

$(document).ready(function () {
  initDataTable();
  bindEvents();
});


function initDataTable() {
  tablaData = $("#tablaCategorias").DataTable({
    responsive: true,
    ajax: {
      url: "/Categoria/GetCategorias",
      type: "GET",
      datatype: "json",
      error: function (xhr, error, thrown) {
        console.error("Error al cargar datos:", error);
        Swal.fire({
          icon: "error",
          title: "Error",
          text: "No se pudieron cargar las categorías",
        });
      },
    },
    columns: [
      { data: "idCategoria", width: "10%" },
      { data: "descripcion", width: "50%" },
      {
        data: "esActivo",
        width: "15%",
        render: function (data) {
          if (data == 1) {
            return '<span class="badge bg-success">Activo</span>';
          } else {
            return '<span class="badge bg-danger">Inactivo</span>';
          }
        },
      },
      {
        data: null,
        width: "15%",
        render: function (data, type, row) {
          return `
            <button class="btn btn-sm btn-primary me-1"
                    onclick="abrirModalEditar(${row.idCategoria})"
                    title="Editar">
              <i class="ri-edit-line"></i>
            </button>
          <button class="btn btn-sm btn-danger"
                    onclick="eliminarCategoria(${
                      row.idCategoria
                    }, '${escaparTexto(row.descripcion)}')"
                    title="Eliminar">
              <i class="ri-delete-bin-line"></i>
            </button>
          `;
        },
        orderable: false,
        searchable: false,
      },
    ],
    order: [[0, "desc"]],
    language: {
      url: "https://cdn.datatables.net/plug-ins/1.11.5/i18n/es-ES.json",
    },
  });
}

function bindEvents() {
  // Botón nueva categoría
  $("#btnNuevaCategoria").on("click", function () {
    $("#formCrearCategoria")[0].reset();
    $("#modalCrearCategoria").modal("show");
  });

  // Guardar nueva categoría
  $("#btnGuardarCrear").on("click", function () {
    crearCategoria();
  });

  // Guardar edición
  $("#btnGuardarEditar").on("click", function () {
    editarCategoria();
  });
}

function crearCategoria() {
  const descripcion = $("#txtDescripcionCrear").val().trim();

  if (descripcion === "") {
    Swal.fire({
      icon: "warning",
      title: "Campo requerido",
      text: "Debe ingresar una descripción",
    });
    return;
  }

  const modelo = {
    descripcion: descripcion,
    esActivo: 1,
  };

  $.ajax({
    url: "/Categoria/Crear",
    type: "POST",
    contentType: "application/json",
    data: JSON.stringify(modelo),
    success: function (data) {
      if (data.success) {
        $("#modalCrearCategoria").modal("hide");
        tablaData.ajax.reload();
        Swal.fire({
          icon: "success",
          title: "Éxito",
          text: data.message,
          timer: 2000,
          showConfirmButton: false,
        });
      } else {
        Swal.fire({
          icon: "error",
          title: "Error",
          text: data.message,
        });
      }
    },
    error: function (xhr) {
      console.error("Error:", xhr);
      Swal.fire({
        icon: "error",
        title: "Error",
        text: "Ocurrió un error al crear la categoría",
      });
    },
  });
}

function abrirModalEditar(id) {
  $.ajax({
    url: `/Categoria/GetById?id=${id}`,
    type: "GET",
    success: function (result) {
      if (result.success) {
        $("#txtIdEditar").val(result.data.idCategoria);
        $("#txtDescripcionEditar").val(result.data.descripcion);
        $("#chkActivoEditar").prop("checked", result.data.esActivo == 1);
        $("#modalEditarCategoria").modal("show");
      } else {
        Swal.fire({
          icon: "error",
          title: "Error",
          text: result.message,
        });
      }
    },
    error: function (xhr) {
      console.error("Error:", xhr);
      Swal.fire({
        icon: "error",
        title: "Error",
        text: "No se pudo obtener la información de la categoría",
      });
    },
  });
}

function editarCategoria() {
  const descripcion = $("#txtDescripcionEditar").val().trim();

  if (descripcion === "") {
    Swal.fire({
      icon: "warning",
      title: "Campo requerido",
      text: "Debe ingresar una descripción",
    });
    return;
  }

  const modelo = {
    idCategoria: parseInt($("#txtIdEditar").val()),
    descripcion: descripcion,
    esActivo: $("#chkActivoEditar").is(":checked") ? 1 : 0,
  };

  $.ajax({
    url: "/Categoria/Editar",
    type: "POST",
    contentType: "application/json",
    data: JSON.stringify(modelo),
    success: function (data) {
      if (data.success) {
        $("#modalEditarCategoria").modal("hide");
        tablaData.ajax.reload();
        Swal.fire({
          icon: "success",
          title: "Éxito",
          text: data.message,
          timer: 2000,
          showConfirmButton: false,
        });
      } else {
        Swal.fire({
          icon: "error",
          title: "Error",
          text: data.message,
        });
      }
    },
    error: function (xhr) {
      console.error("Error:", xhr);
      Swal.fire({
        icon: "error",
        title: "Error",
        text: "Ocurrió un error al actualizar la categoría",
      });
    },
  });
}
function eliminarCategoria(id, descripcion) {
  Swal.fire({
    title: "¿Está seguro?",
    text: `Se eliminará la categoría: ${descripcion}`,
    icon: "warning",
    showCancelButton: true,
    confirmButtonColor: "#d33",
    cancelButtonColor: "#3085d6",
    confirmButtonText: "Sí, eliminar",
    cancelButtonText: "Cancelar",
  }).then((result) => {
    if (result.isConfirmed) {
      $.ajax({
        url: `/Categoria/Eliminar?id=${id}`,
        type: "POST",
        success: function (response) {
          if (response.estado === true) {
            tablaData.ajax.reload();
            Swal.fire({
              icon: "success",
              title: "Eliminado",
              text: response.mensaje || "Categoría eliminada correctamente",
              timer: 2000,
              showConfirmButton: false,
            });
          } else {
            Swal.fire({
              icon: "error",
              title: "Error",
              text: response.mensaje || "No se pudo eliminar la categoría",
            });
          }
        },
        error: function (xhr) {
          console.error("Error:", xhr);
          let mensaje = "Ocurrió un error al eliminar la categoría";

          try {
            const err = xhr.responseJSON;
            mensaje = err.mensaje || err.Mensaje || mensaje;
          } catch (e) {}

          Swal.fire({
            icon: "error",
            title: "Error",
            text: mensaje,
          });
        },
      });
    }
  });
}

function escaparTexto(texto) {
  return texto.replace(/'/g, "\\'").replace(/"/g, '\\"');
}
