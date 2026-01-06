let chartVentas = null;
let chartProductos = null;

$(document).ready(function () {
  cargarResumen();
});

function cargarResumen() {
  $.ajax({
    url: "/Dashboard/ObtenerResumen",
    type: "GET",
    success: function (response) {
      if (response.estado === true && response.objeto) {
        const data = response.objeto;

        // Actualizar cards
        $("#totalVentas").text(data.totalVentas);
        $("#totalIngresos").text(
          `S/ ${parseFloat(data.totalIngresos).toFixed(2)}`
        );
        $("#totalProductos").text(data.totalProductos);
        $("#totalCategorias").text(data.totalCategorias);

        // Crear gráficos
        crearGraficoVentas(data.ventasUltimaSemana);
        crearGraficoProductos(data.productosTopUltimaSemana);
      }
    },
    error: function (xhr) {
      console.error("Error al cargar resumen:", xhr);
      Swal.fire({
        icon: "error",
        title: "Error",
        text: "No se pudo cargar el resumen del dashboard",
      });
    },
  });
}

function crearGraficoVentas(datos) {
  if (!datos || datos.length === 0) {
    return;
  }

  // Extraer fechas y totales
  const fechas = datos.map((item) => item.fecha);
  const totales = datos.map((item) => item.total);

  // Destruir gráfico anterior si existe
  if (chartVentas) {
    chartVentas.destroy();
  }

  const ctx = document.getElementById("chartVentasSemana");

  chartVentas = new Chart(ctx, {
    type: "line",
    data: {
      labels: fechas,
      datasets: [
        {
          label: "Ventas",
          data: totales,
          borderColor: "rgb(75, 192, 192)",
          backgroundColor: "rgba(75, 192, 192, 0.2)",
          tension: 0.4,
          fill: true,
          borderWidth: 2,
          pointRadius: 5,
          pointHoverRadius: 7,
          pointBackgroundColor: "rgb(75, 192, 192)",
          pointBorderColor: "#fff",
          pointBorderWidth: 2,
        },
      ],
    },
    options: {
      responsive: true,
      maintainAspectRatio: false,
      plugins: {
        legend: {
          display: true,
          position: "top",
        },
        tooltip: {
          callbacks: {
            label: function (context) {
              return `Ventas: ${context.parsed.y}`;
            },
          },
        },
      },
      scales: {
        y: {
          beginAtZero: true,
          ticks: {
            stepSize: 1,
          },
          grid: {
            color: "rgba(0, 0, 0, 0.05)",
          },
        },
        x: {
          grid: {
            display: false,
          },
        },
      },
    },
  });
}

function crearGraficoProductos(datos) {
  if (!datos || datos.length === 0) {
    return;
  }

  // Tomar solo los top 5
  const top5 = datos.slice(0, 5);

  // Extraer productos y cantidades
  const productos = top5.map((item) => {
    // Truncar nombre si es muy largo
    const nombre =
      item.producto.length > 20
        ? item.producto.substring(0, 20) + "..."
        : item.producto;
    return nombre;
  });
  const cantidades = top5.map((item) => item.cantidad);

  // Colores para las barras
  const colores = [
    "rgba(255, 99, 132, 0.8)",
    "rgba(54, 162, 235, 0.8)",
    "rgba(255, 206, 86, 0.8)",
    "rgba(75, 192, 192, 0.8)",
    "rgba(153, 102, 255, 0.8)",
  ];

  const coloresBorde = [
    "rgb(255, 99, 132)",
    "rgb(54, 162, 235)",
    "rgb(255, 206, 86)",
    "rgb(75, 192, 192)",
    "rgb(153, 102, 255)",
  ];

  // Destruir gráfico anterior si existe
  if (chartProductos) {
    chartProductos.destroy();
  }

  const ctx = document.getElementById("chartProductosTop");

  chartProductos = new Chart(ctx, {
    type: "bar",
    data: {
      labels: productos,
      datasets: [
        {
          label: "Cantidad Vendida",
          data: cantidades,
          backgroundColor: colores,
          borderColor: coloresBorde,
          borderWidth: 2,
        },
      ],
    },
    options: {
      indexAxis: "y", // Barras horizontales
      responsive: true,
      maintainAspectRatio: false,
      plugins: {
        legend: {
          display: false,
        },
        tooltip: {
          callbacks: {
            label: function (context) {
              return `Vendidos: ${context.parsed.x}`;
            },
          },
        },
      },
      scales: {
        x: {
          beginAtZero: true,
          ticks: {
            stepSize: 1,
          },
          grid: {
            color: "rgba(0, 0, 0, 0.05)",
          },
        },
        y: {
          grid: {
            display: false,
          },
        },
      },
    },
  });
}
