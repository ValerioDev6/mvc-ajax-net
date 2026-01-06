let tablaData;

$(document).ready(function () {
  initDataTable();
  bindEvents();
  cargarCategorias();
});

function initDataTable() {
  tablaData = $("#tablaProductos").DataTable({
    responsive: true,
    ajax: {
      url: "/Producto/ListaProductos",
      type: "GET",
      dataSrc: "objeto",
      error: function (xhr, error, thrown) {
        console.error("Error al cargar datos:", error);
        Swal.fire({
          icon: "error",
          title: "Error",
          text: "No se pudieron cargar los productos",
        });
      },
    },
    columns: [
      {
        data: "urlImagen",
        render: function (data) {
          const img = data || "/images/default-product.png";
          return `<img src="${img}" class="rounded avatar-xs" alt="producto" style="width: 50px; height: 50px; object-fit: cover;" />`;
        },
        orderable: false,
        width: "8%",
      },
      {
        data: "codigoBarra",
        width: "12%",
      },
      {
        data: "marca",
        width: "10%",
      },
      {
        data: "descripcion",
        width: "20%",
      },
      {
        data: "nombreCategoria",
        render: function (data) {
          return data ? data : "Sin Categoría";
        },
        width: "12%",
      },
      {
        data: "stock",
        render: function (data) {
          let colorClass = "success";
          if (data <= 10) colorClass = "danger";
          else if (data <= 20) colorClass = "warning";
          return `<span class="badge bg-${colorClass}">${data}</span>`;
        },
        className: "text-center",
        width: "8%",
      },
      {
        data: "precio",
        render: function (data) {
          return `S/ ${parseFloat(data).toFixed(2)}`;
        },
        className: "text-end",
        width: "10%",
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
        className: "text-center",
        width: "8%",
      },
      {
        data: null,
        render: function (data, type, row) {
          return `
            <button class="btn btn-sm btn-primary me-1"
                    onclick="abrirModalEditar(${row.idProducto})"
                    title="Editar">
              <i class="ri-edit-line"></i>
            </button>
            <button class="btn btn-sm btn-danger"
                    onclick="eliminarProducto(${
                      row.idProducto
                    }, '${escaparTexto(row.descripcion)}')"
                    title="Eliminar">
              <i class="ri-delete-bin-line"></i>
            </button>
          `;
        },
        orderable: false,
        searchable: false,
        className: "text-center",
        width: "12%",
      },
    ],
    order: [[1, "asc"]],
    language: {
      url: "https://cdn.datatables.net/plug-ins/1.11.5/i18n/es-ES.json",
    },
  });
}

function bindEvents() {
  $("#btnNuevoProducto").on("click", function () {
    abrirModalCrear();
  });

  $("#btnGuardarCrear").on("click", function () {
    crearProducto();
  });

  $("#btnGuardarEditar").on("click", function () {
    editarProducto();
  });

  $("#txtImagenCrear").on("change", function (e) {
    const file = e.target.files[0];
    if (file) {
      const reader = new FileReader();
      reader.onload = function (event) {
        $("#imgVistaPrevia").attr("src", event.target.result).show();
      };
      reader.readAsDataURL(file);
    } else {
      $("#imgVistaPrevia").hide();
    }
  });

  $("#txtImagenEditar").on("change", function (e) {
    const file = e.target.files[0];
    if (file) {
      const reader = new FileReader();
      reader.onload = function (event) {
        $("#imgVistaPreviaEditar").attr("src", event.target.result).show();
      };
      reader.readAsDataURL(file);
    } else {
      $("#imgVistaPreviaEditar").hide();
    }
  });
}

function cargarCategorias() {
  $.ajax({
    url: "/Producto/ObtenerCategorias",
    type: "GET",
    success: function (response) {
      if (response.estado === true) {
        const select1 = $("#cboCategoriaCrear");
        const select2 = $("#cboCategoriaEditar");

        select1
          .empty()
          .append('<option value="">Seleccione una categoría</option>');
        select2
          .empty()
          .append('<option value="">Seleccione una categoría</option>');

        response.objeto.forEach(function (cat) {
          select1.append(
            `<option value="${cat.idCategoria}">${cat.descripcion}</option>`
          );
          select2.append(
            `<option value="${cat.idCategoria}">${cat.descripcion}</option>`
          );
        });
      }
    },
    error: function (xhr) {
      console.error("Error al cargar categorías:", xhr);
    },
  });
}

function abrirModalCrear() {
  $("#formCrearProducto")[0].reset();
  $("#imgVistaPrevia").hide();
  $("#chkActivoCrear").prop("checked", true);
  $("#modalCrearProducto").modal("show");
}

function crearProducto() {
  const codigoBarra = $("#txtCodigoBarraCrear").val().trim();
  const marca = $("#txtMarcaCrear").val().trim();
  const descripcion = $("#txtDescripcionCrear").val().trim();
  const categoria = $("#cboCategoriaCrear").val();
  const stock = $("#txtStockCrear").val();
  const precio = $("#txtPrecioCrear").val();

  if (!codigoBarra || !marca || !descripcion || !categoria) {
    Swal.fire({
      icon: "warning",
      title: "Campos requeridos",
      text: "Debe completar todos los campos obligatorios",
    });
    return;
  }

  const formData = new FormData();

  const modelo = {
    codigoBarra: codigoBarra,
    marca: marca,
    descripcion: descripcion,
    idCategoria: parseInt(categoria),
    stock: parseInt(stock),
    precio: parseFloat(precio),
    esActivo: $("#chkActivoCrear").is(":checked") ? 1 : 0,
  };

  formData.append("modelo", JSON.stringify(modelo));

  const imagen = $("#txtImagenCrear")[0].files[0];
  if (imagen) {
    formData.append("imagen", imagen);
  }

  $.ajax({
    url: "/Producto/Crear",
    type: "POST",
    data: formData,
    processData: false,
    contentType: false,
    success: function (response) {
      if (response.estado === true) {
        $("#modalCrearProducto").modal("hide");
        tablaData.ajax.reload();
        Swal.fire({
          icon: "success",
          title: "Éxito",
          text: response.mensaje || "Producto creado correctamente",
          timer: 2000,
          showConfirmButton: false,
        });
      } else {
        Swal.fire({
          icon: "error",
          title: "Error",
          text: response.mensaje || "No se pudo crear el producto",
        });
      }
    },
    error: function (xhr) {
      console.error("Error:", xhr);
      let mensaje = "Ocurrió un error al crear el producto";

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

function abrirModalEditar(id) {
  $.ajax({
    url: `/Producto/GetById?id=${id}`,
    type: "GET",
    success: function (result) {
      if (result.estado === true && result.objeto) {
        const producto = result.objeto;

        $("#txtIdEditar").val(producto.idProducto);
        $("#txtCodigoBarraEditar").val(producto.codigoBarra);
        $("#txtMarcaEditar").val(producto.marca);
        $("#txtDescripcionEditar").val(producto.descripcion);
        $("#cboCategoriaEditar").val(producto.idCategoria);
        $("#txtStockEditar").val(producto.stock);
        $("#txtPrecioEditar").val(producto.precio);
        $("#chkActivoEditar").prop("checked", producto.esActivo == 1);

        const imgUrl = producto.urlImagen || "/images/default-product.png";
        $("#imgActual").attr("src", imgUrl);
        $("#imgVistaPreviaEditar").hide();

        $("#modalEditarProducto").modal("show");
      } else {
        Swal.fire({
          icon: "error",
          title: "Error",
          text: result.mensaje || "No se pudo obtener la información",
        });
      }
    },
    error: function (xhr) {
      console.error("Error:", xhr);
      let mensaje = "No se pudo obtener la información del producto";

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

function editarProducto() {
  const codigoBarra = $("#txtCodigoBarraEditar").val().trim();
  const marca = $("#txtMarcaEditar").val().trim();
  const descripcion = $("#txtDescripcionEditar").val().trim();
  const categoria = $("#cboCategoriaEditar").val();
  const stock = $("#txtStockEditar").val();
  const precio = $("#txtPrecioEditar").val();

  if (!codigoBarra || !marca || !descripcion || !categoria) {
    Swal.fire({
      icon: "warning",
      title: "Campos requeridos",
      text: "Debe completar todos los campos obligatorios",
    });
    return;
  }

  const formData = new FormData();

  const modelo = {
    idProducto: parseInt($("#txtIdEditar").val()),
    codigoBarra: codigoBarra,
    marca: marca,
    descripcion: descripcion,
    idCategoria: parseInt(categoria),
    stock: parseInt(stock),
    precio: parseFloat(precio),
    esActivo: $("#chkActivoEditar").is(":checked") ? 1 : 0,
  };

  formData.append("modelo", JSON.stringify(modelo));

  const imagen = $("#txtImagenEditar")[0].files[0];
  if (imagen) {
    formData.append("imagen", imagen);
  }

  $.ajax({
    url: "/Producto/Editar",
    type: "POST",
    data: formData,
    processData: false,
    contentType: false,
    success: function (response) {
      if (response.estado === true) {
        $("#modalEditarProducto").modal("hide");
        tablaData.ajax.reload();
        Swal.fire({
          icon: "success",
          title: "Éxito",
          text: response.mensaje || "Producto actualizado correctamente",
          timer: 2000,
          showConfirmButton: false,
        });
      } else {
        Swal.fire({
          icon: "error",
          title: "Error",
          text: response.mensaje || "No se pudo actualizar el producto",
        });
      }
    },
    error: function (xhr) {
      console.error("Error:", xhr);
      let mensaje = "Ocurrió un error al actualizar el producto";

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

function eliminarProducto(id, descripcion) {
  Swal.fire({
    title: "¿Está seguro?",
    text: `Se eliminará el producto: ${descripcion}`,
    icon: "warning",
    showCancelButton: true,
    confirmButtonColor: "#d33",
    cancelButtonColor: "#3085d6",
    confirmButtonText: "Sí, eliminar",
    cancelButtonText: "Cancelar",
  }).then((result) => {
    if (result.isConfirmed) {
      $.ajax({
        url: `/Producto/Eliminar?id=${id}`,
        type: "POST",
        success: function (response) {
          if (response.estado === true) {
            tablaData.ajax.reload();
            Swal.fire({
              icon: "success",
              title: "Eliminado",
              text: response.mensaje || "Producto eliminado correctamente",
              timer: 2000,
              showConfirmButton: false,
            });
          } else {
            Swal.fire({
              icon: "error",
              title: "Error",
              text: response.mensaje || "No se pudo eliminar el producto",
            });
          }
        },
        error: function (xhr) {
          console.error("Error:", xhr);
          let mensaje = "Ocurrió un error al eliminar el producto";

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
