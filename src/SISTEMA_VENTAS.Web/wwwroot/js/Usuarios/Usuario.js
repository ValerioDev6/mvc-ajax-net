let tablaData;

$(document).ready(function () {
  initDataTable();
});

function initDataTable() {
  tablaData = $("#tablaUsuarios").DataTable({
    responsive: true,
    ajax: {
      url: "/Usuario/ListaUsuarios",
      type: "GET",
      error: function (xhr, error, thrown) {
        console.error("Error al cargar datos:", error);
        Swal.fire({
          icon: "error",
          title: "Error",
          text: "No se pudieron cargar los usuarios",
        });
      },
    },
    columns: [
      {
        data: "urlFoto",
        render: function (data) {
          const img = data || "/images/default-user.png";
          return `<img src="${img}" class="rounded-circle avatar-xs" alt="user" />`;
        },
        orderable: false,
      },
      { data: "nombre" },
      { data: "correo" },
      { data: "telefono" },
      {
        data: "nombreRol",
        render: function (data) {
          return data ? data : "Sin Rol";
        },
      },
      {
        data: "esActivo",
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
        render: function (data, type, row) {
          return `
          <div class="dropdown">
            <a href="#" role="button" id="dropdownMenuLink${row.idUsuario}"
              data-bs-toggle="dropdown" aria-expanded="false">
              <i class="ri-more-2-fill"></i>
            </a>
            <ul class="dropdown-menu" aria-labelledby="dropdownMenuLink${row.idUsuario}">
              <li>
                <a class="dropdown-item" href="/Usuario/Edit/${row.idUsuario}">
                  <i class="ri-pencil-line me-2"></i>Editar
                </a>
              </li>
              <li>
                <a class="dropdown-item text-danger" href="javascript:void(0);"
                  onclick="eliminarUsuario(${row.idUsuario})">
                  <i class="ri-delete-bin-line me-2"></i>Eliminar
                </a>
              </li>
            </ul>
          </div>
        `;
        },
        orderable: false,
        searchable: false,
      },
    ],
    language: {
      url: "//cdn.datatables.net/plug-ins/1.11.5/i18n/es-ES.json",
    },
    dom: "Bfrtip",
    buttons: [
      {
        extend: "excelHtml5",
        text: '<i class="ri-file-excel-line me-1"></i> Excel',
        titleAttr: "Exportar a Excel",
        className: "btn btn-success btn-sm",
      },
      {
        extend: "pdfHtml5",
        text: '<i class="ri-file-pdf-line me-1"></i> PDF',
        titleAttr: "Exportar a PDF",
        className: "btn btn-danger btn-sm",
      },
      {
        extend: "print",
        text: '<i class="ri-printer-line me-1"></i> Imprimir',
        titleAttr: "Imprimir",
        className: "btn btn-info btn-sm",
      },
    ],
    order: [[1, "asc"]],
  });
}
function eliminarUsuario(id) {
  Swal.fire({
    title: "¿Está seguro?",
    text: "No podrá revertir esta acción",
    icon: "warning",
    showCancelButton: true,
    confirmButtonColor: "#3085d6",
    cancelButtonColor: "#d33",
    confirmButtonText: "Sí, eliminar",
    cancelButtonText: "Cancelar",
  }).then((result) => {
    if (result.isConfirmed) {
      $.ajax({
        url: `/Usuario/Delete/${id}`,
        type: "DELETE",
        success: function (response) {
          if (response.estado === true) {
            Swal.fire({
              icon: "success",
              title: "Eliminado",
              text: "Usuario eliminado correctamente",
              timer: 2000,
              showConfirmButton: false,
            });
            tablaData.ajax.reload();
          } else {
            Swal.fire(
              "Error",
              response.mensaje || "No se pudo eliminar",
              "error"
            );
          }
        },
        error: function (xhr) {
          console.error("❌ Error:", xhr);
          let mensaje = "No se pudo eliminar el usuario";

          try {
            const err = xhr.responseJSON;
            mensaje = err.mensaje || err.Mensaje || mensaje;
          } catch (e) {}

          Swal.fire("Error", mensaje, "error");
        },
      });
    }
  });
}
