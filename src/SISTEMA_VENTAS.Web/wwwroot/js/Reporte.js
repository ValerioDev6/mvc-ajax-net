let tablaData;
let datosReporte = [];

$(document).ready(function () {
  initDataTable();
  bindEvents();
  establecerFechasPorDefecto();
});

function bindEvents() {
  $("#btnGenerarReporte").on("click", function () {
    generarReporte();
  });

  $("#btnExportarExcel").on("click", function () {
    exportarExcel();
  });
}

function establecerFechasPorDefecto() {
  const hoy = new Date();
  const primerDiaMes = new Date(hoy.getFullYear(), hoy.getMonth(), 1);

  $("#txtFechaInicio").val(formatearFechaInput(primerDiaMes));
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
  tablaData = $("#tablaReporte").DataTable({
    responsive: true,
    data: [],
    columns: [
      {
        data: "numeroVenta",
        width: "10%",
      },
      {
        data: "tipoDocumentoVenta",
        width: "10%",
      },
      {
        data: "usuario",
        width: "12%",
      },
      {
        data: "descripcionProducto",
        width: "20%",
      },
      {
        data: "marcaProducto",
        width: "10%",
      },
      {
        data: "categoriaProducto",
        width: "10%",
      },
      {
        data: "cantidad",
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
    ],
    order: [[9, "desc"]],
    language: {
      url: "https://cdn.datatables.net/plug-ins/1.11.5/i18n/es-ES.json",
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
  });
}

function generarReporte() {
  const fechaInicio = $("#txtFechaInicio").val();
  const fechaFin = $("#txtFechaFin").val();

  if (!fechaInicio || !fechaFin) {
    Swal.fire({
      icon: "warning",
      title: "Campos requeridos",
      text: "Debe ingresar fecha de inicio y fin",
    });
    return;
  }

  if (new Date(fechaInicio) > new Date(fechaFin)) {
    Swal.fire({
      icon: "warning",
      title: "Fechas inválidas",
      text: "La fecha de inicio no puede ser mayor que la fecha fin",
    });
    return;
  }

  Swal.fire({
    title: "Generando...",
    text: "Procesando reporte de ventas",
    allowOutsideClick: false,
    didOpen: () => {
      Swal.showLoading();
    },
  });

  $.ajax({
    url: `/Venta/Reporte?fechaIncio=${formatearFecha(
      fechaInicio
    )}&fechaFin=${formatearFecha(fechaFin)}`,
    type: "GET",
    success: function (response) {
      Swal.close();

      if (
        response.estado === true &&
        response.objeto &&
        response.objeto.length > 0
      ) {
        datosReporte = response.objeto;

        tablaData.clear();
        tablaData.rows.add(datosReporte);
        tablaData.draw();

        calcularResumen();
        $("#seccionResumen").show();
        $("#btnExportarExcel").show();

        Swal.fire({
          icon: "success",
          title: "Reporte generado",
          text: `Se encontraron ${datosReporte.length} registro(s)`,
          timer: 2000,
          showConfirmButton: false,
        });
      } else {
        datosReporte = [];
        tablaData.clear().draw();
        $("#seccionResumen").hide();
        $("#btnExportarExcel").hide();

        Swal.fire({
          icon: "info",
          title: "Sin resultados",
          text: "No se encontraron ventas en el período seleccionado",
        });
      }
    },
    error: function (xhr) {
      Swal.close();
      console.error("Error:", xhr);

      let mensaje = "Ocurrió un error al generar el reporte";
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

function calcularResumen() {
  // Agrupar por número de venta para contar ventas únicas
  const ventasUnicas = [
    ...new Set(datosReporte.map((item) => item.numeroVenta)),
  ];
  const totalVentas = ventasUnicas.length;

  // Total de productos vendidos (suma de cantidades)
  const totalProductos = datosReporte.reduce(
    (sum, item) => sum + item.cantidad,
    0
  );

  // Sub total y total
  const totalGeneral = datosReporte.reduce((sum, item) => sum + item.total, 0);

  // Calcular sub total (sin IGV) - asumiendo 18% IGV
  const subTotal = totalGeneral / 1.18;

  $("#totalVentas").text(totalVentas);
  $("#totalProductos").text(totalProductos);
  $("#subTotalGeneral").text(`S/ ${subTotal.toFixed(2)}`);
  $("#totalGeneral").text(`S/ ${totalGeneral.toFixed(2)}`);
}

function exportarExcel() {
  if (datosReporte.length === 0) {
    Swal.fire({
      icon: "warning",
      title: "Sin datos",
      text: "No hay datos para exportar",
    });
    return;
  }

  // Trigger del botón de exportación de DataTables
  tablaData.button(".buttons-excel").trigger();
}
