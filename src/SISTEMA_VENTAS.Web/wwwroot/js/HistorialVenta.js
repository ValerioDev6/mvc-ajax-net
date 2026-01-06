let tablaData;

$(document).ready(function () {
  initDataTable();
  bindEvents();
  establecerFechasPorDefecto();
});

function bindEvents() {
  $("#btnBuscar").on("click", function () {
    buscarVentas();
  });
}

function establecerFechasPorDefecto() {
  const hoy = new Date();
  const hace30Dias = new Date();
  hace30Dias.setDate(hoy.getDate() - 30);

  $("#txtFechaInicio").val(formatearFechaInput(hace30Dias));
  $("#txtFechaFin").val(formatearFechaInput(hoy));
}

function formatearFechaInput(fecha) {
  const year = fecha.getFullYear();
  const month = String(fecha.getMonth() + 1).padStart(2, "0");
  const day = String(fecha.getDate()).padStart(2, "0");
  return `${year}-${month}-${day}`;
}

function formatearFecha(fecha) {
  const partes = fecha.split("-");
  return `${partes[2]}/${partes[1]}/${partes[0]}`;
}

function initDataTable() {
  tablaData = $("#tablaHistorial").DataTable({
    responsive: true,
    data: [],
    columns: [
      {
        data: "numeroVenta",
        width: "10%",
      },
      {
        data: "tipoDocumentoVenta",
        width: "12%",
      },
      {
        data: "nombreCliente",
        width: "18%",
      },
      {
        data: "documentoCliente",
        width: "12%",
      },
      {
        data: "usuario",
        width: "12%",
      },
      {
        data: "subTotal",
        render: function (data) {
          return `S/ ${parseFloat(data).toFixed(2)}`;
        },
        className: "text-end",
        width: "10%",
      },
      {
        data: "impuestoTotal",
        render: function (data) {
          return `S/ ${parseFloat(data).toFixed(2)}`;
        },
        className: "text-end",
        width: "8%",
      },
      {
        data: "total",
        render: function (data) {
          return `<span class="fw-bold">S/ ${parseFloat(data).toFixed(
            2
          )}</span>`;
        },
        className: "text-end",
        width: "10%",
      },
      {
        data: "fechaRegistro",
        render: function (data) {
          const fecha = new Date(data);
          return fecha.toLocaleDateString("es-PE");
        },
        className: "text-center",
        width: "10%",
      },
      {
        data: null,
        render: function (data, type, row) {
          return `
            <button class="btn btn-sm btn-info"
                    onclick="verDetalle('${row.numeroVenta}')"
                    title="Ver Detalle">
              <i class="ri-eye-line"></i>
            </button>
          `;
        },
        orderable: false,
        searchable: false,
        className: "text-center",
        width: "8%",
      },
    ],
    order: [[0, "desc"]],
    language: {
      url: "https://cdn.datatables.net/plug-ins/1.11.5/i18n/es-ES.json",
    },
  });
}

function buscarVentas() {
  const fechaInicio = $("#txtFechaInicio").val();
  const fechaFin = $("#txtFechaFin").val();
  const numeroVenta = $("#txtNumeroVenta").val().trim();

  // Validar que al menos un criterio esté presente
  if (!fechaInicio && !fechaFin && !numeroVenta) {
    Swal.fire({
      icon: "warning",
      title: "Filtros requeridos",
      text: "Debe ingresar al menos un criterio de búsqueda",
    });
    return;
  }

  // Si busca por fechas, ambas deben estar presentes
  if ((fechaInicio && !fechaFin) || (!fechaInicio && fechaFin)) {
    Swal.fire({
      icon: "warning",
      title: "Fechas incompletas",
      text: "Debe ingresar fecha de inicio y fin",
    });
    return;
  }

  // Validar que fecha inicio no sea mayor que fecha fin
  if (fechaInicio && fechaFin && new Date(fechaInicio) > new Date(fechaFin)) {
    Swal.fire({
      icon: "warning",
      title: "Fechas inválidas",
      text: "La fecha de inicio no puede ser mayor que la fecha fin",
    });
    return;
  }

  let url = "/Venta/Historial?";

  if (numeroVenta) {
    url += `numeraVenta=${encodeURIComponent(numeroVenta)}`;
  } else {
    url += `fechaIncio=${formatearFecha(fechaInicio)}&fechaFin=${formatearFecha(
      fechaFin
    )}`;
  }

  Swal.fire({
    title: "Buscando...",
    text: "Consultando ventas",
    allowOutsideClick: false,
    didOpen: () => {
      Swal.showLoading();
    },
  });

  $.ajax({
    url: url,
    type: "GET",
    success: function (response) {
      Swal.close();

      if (response.data && response.data.length > 0) {
        tablaData.clear();
        tablaData.rows.add(response.data);
        tablaData.draw();

        Swal.fire({
          icon: "success",
          title: "Búsqueda completada",
          text: `Se encontraron ${response.data.length} venta(s)`,
          timer: 2000,
          showConfirmButton: false,
        });
      } else {
        tablaData.clear().draw();
        Swal.fire({
          icon: "info",
          title: "Sin resultados",
          text: "No se encontraron ventas con los criterios especificados",
        });
      }
    },
    error: function (xhr) {
      Swal.close();
      console.error("Error:", xhr);

      let mensaje = "Ocurrió un error al buscar las ventas";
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

function verDetalle(numeroVenta) {
  $.ajax({
    url: `/Venta/Detalle?numeroVenta=${encodeURIComponent(numeroVenta)}`,
    type: "GET",
    success: function (response) {
      if (response.estado === true && response.objeto) {
        mostrarDetalle(response.objeto);
      } else {
        Swal.fire({
          icon: "error",
          title: "Error",
          text: response.mensaje || "No se pudo obtener el detalle",
        });
      }
    },
    error: function (xhr) {
      console.error("Error:", xhr);

      let mensaje = "Ocurrió un error al obtener el detalle";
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

function mostrarDetalle(venta) {
  // Información general
  $("#detalleNumero").text(venta.numeroVenta);
  $("#detalleTipoDoc").text(venta.tipoDocumentoVenta);

  const fecha = new Date(venta.fechaRegistro);
  $("#detalleFecha").text(fecha.toLocaleString("es-PE"));

  $("#detalleUsuario").text(venta.usuario);
  $("#detalleCliente").text(venta.nombreCliente);
  $("#detalleDocCliente").text(venta.documentoCliente || "Sin documento");

  // Detalle de productos
  const tbody = $("#tbodyDetalleProductos");
  tbody.empty();

  if (venta.detalleVenta && venta.detalleVenta.length > 0) {
    venta.detalleVenta.forEach(function (item, index) {
      const fila = `
        <tr>
          <td>${index + 1}</td>
          <td>${item.descripcionProducto}</td>
          <td>${item.marcaProducto || "N/A"}</td>
          <td>${item.categoriaProducto || "N/A"}</td>
          <td class="text-center">${item.cantidad}</td>
          <td class="text-end">S/ ${parseFloat(item.precio).toFixed(2)}</td>
          <td class="text-end fw-bold">S/ ${parseFloat(item.total).toFixed(
            2
          )}</td>
        </tr>
      `;
      tbody.append(fila);
    });
  } else {
    tbody.append(`
      <tr>
        <td colspan="7" class="text-center text-muted">Sin productos</td>
      </tr>
    `);
  }

  // Totales
  $("#detalleSubTotal").text(`S/ ${parseFloat(venta.subTotal).toFixed(2)}`);
  $("#detalleIGV").text(`S/ ${parseFloat(venta.impuestoTotal).toFixed(2)}`);
  $("#detalleTotal").text(`S/ ${parseFloat(venta.total).toFixed(2)}`);

  // Mostrar modal
  $("#modalDetalleVenta").modal("show");
}

function imprimirVenta() {
  window.print();
}
