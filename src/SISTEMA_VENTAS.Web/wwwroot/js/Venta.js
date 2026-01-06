let carrito = [];
let porcentajeImpuesto = 0;

$(document).ready(function () {
  cargarTipoDocumento();
  obtenerImpuesto();
  bindEvents();
});

function bindEvents() {
  $("#btnBuscarProducto").on("click", function () {
    buscarProducto();
  });

  $("#txtBuscarProducto").on("keypress", function (e) {
    if (e.which === 13) {
      buscarProducto();
    }
  });

  $("#btnRegistrarVenta").on("click", function () {
    registrarVenta();
  });
}

function cargarTipoDocumento() {
  $.ajax({
    url: "/Venta/ListaTipoDocumentoVenta",
    type: "GET",
    success: function (response) {
      const select = $("#cboTipoDocumentoVenta");
      select.empty().append('<option value="">Seleccione...</option>');

      if (
        response.estado === true &&
        response.objeto &&
        response.objeto.length > 0
      ) {
        response.objeto.forEach(function (doc) {
          select.append(
            `<option value="${doc.idTipoDocumentoVenta}">${doc.descripcion}</option>`
          );
        });
      }
    },
    error: function (xhr) {
      console.error("Error al cargar tipos de documento:", xhr);
    },
  });
}

function obtenerImpuesto() {
  $.ajax({
    url: "/Negocio/Obtener",
    type: "GET",
    success: function (response) {
      if (response.estado === true && response.objeto) {
        porcentajeImpuesto = response.objeto.porcentajeImpuesto || 0;
      }
    },
    error: function (xhr) {
      console.error("Error al obtener impuesto:", xhr);
      porcentajeImpuesto = 18; // Default 18%
    },
  });
}

function buscarProducto() {
  const busqueda = $("#txtBuscarProducto").val().trim();

  if (busqueda === "") {
    Swal.fire({
      icon: "warning",
      title: "Búsqueda vacía",
      text: "Ingrese un término de búsqueda",
    });
    return;
  }

  $.ajax({
    url: `/Venta/ObtenerProducto?busqueda=${encodeURIComponent(busqueda)}`,
    type: "GET",
    success: function (response) {
      if (
        response.estado === true &&
        response.objeto &&
        response.objeto.length > 0
      ) {
        mostrarResultados(response.objeto);
      } else {
        $("#resultadosBusqueda").hide();
        Swal.fire({
          icon: "info",
          title: "Sin resultados",
          text: "No se encontraron productos con ese criterio",
        });
      }
    },
    error: function (xhr) {
      console.error("Error al buscar producto:", xhr);
      Swal.fire({
        icon: "error",
        title: "Error",
        text: "Ocurrió un error al buscar el producto",
      });
    },
  });
}

function mostrarResultados(productos) {
  const tbody = $("#tbodyResultados");
  tbody.empty();

  productos.forEach(function (prod) {
    const img = prod.urlImagen || "/images/default-product.png";
    const stockClass = prod.stock <= 10 ? "text-danger" : "text-success";

    const fila = `
      <tr>
        <td><img src="${img}" alt="producto" style="width: 40px; height: 40px; object-fit: cover;"></td>
        <td>${prod.codigoBarra || "N/A"}</td>
        <td>${prod.marca || "N/A"}</td>
        <td>${prod.descripcion}</td>
        <td class="${stockClass} fw-bold">${prod.stock}</td>
        <td>S/ ${parseFloat(prod.precio).toFixed(2)}</td>
        <td>
          <button class="btn btn-sm btn-primary" onclick="agregarAlCarrito(${
            prod.idProducto
          }, '${escaparTexto(prod.descripcion)}', ${prod.precio}, ${
      prod.stock
    }, '${prod.codigoBarra}')">
            <i class="ri-add-line"></i>
          </button>
        </td>
      </tr>
    `;
    tbody.append(fila);
  });

  $("#resultadosBusqueda").show();
}

function agregarAlCarrito(idProducto, descripcion, precio, stock, codigoBarra) {
  // Verificar si ya está en el carrito
  const existente = carrito.find((item) => item.idProducto === idProducto);

  if (existente) {
    if (existente.cantidad >= stock) {
      Swal.fire({
        icon: "warning",
        title: "Stock insuficiente",
        text: `Solo hay ${stock} unidades disponibles`,
      });
      return;
    }
    existente.cantidad++;
    existente.total = existente.cantidad * existente.precio;
  } else {
    if (stock <= 0) {
      Swal.fire({
        icon: "error",
        title: "Sin stock",
        text: "Este producto no tiene stock disponible",
      });
      return;
    }

    carrito.push({
      idProducto: idProducto,
      descripcion: descripcion,
      codigoBarra: codigoBarra,
      precio: precio,
      cantidad: 1,
      total: precio,
      stockDisponible: stock,
    });
  }

  actualizarCarrito();
  $("#txtBuscarProducto").val("").focus();
}

function actualizarCarrito() {
  const tbody = $("#tbodyCarrito");
  tbody.empty();

  if (carrito.length === 0) {
    tbody.append(`
      <tr>
        <td colspan="6" class="text-center text-muted">
          <i class="ri-shopping-cart-2-line" style="font-size: 48px;"></i>
          <p class="mt-2">Carrito vacío. Busca y agrega productos.</p>
        </td>
      </tr>
    `);
    $("#badgeCantidad").text("0");
    calcularTotales();
    return;
  }

  carrito.forEach(function (item, index) {
    const fila = `
      <tr>
        <td>${item.codigoBarra}</td>
        <td>${item.descripcion}</td>
        <td>S/ ${parseFloat(item.precio).toFixed(2)}</td>
        <td>
          <div class="input-group input-group-sm">
            <button class="btn btn-outline-secondary" onclick="cambiarCantidad(${index}, -1)">
              <i class="ri-subtract-line"></i>
            </button>
            <input type="number" class="form-control text-center" value="${
              item.cantidad
            }"
                   onchange="actualizarCantidad(${index}, this.value)" min="1" max="${
      item.stockDisponible
    }">
            <button class="btn btn-outline-secondary" onclick="cambiarCantidad(${index}, 1)">
              <i class="ri-add-line"></i>
            </button>
          </div>
        </td>
        <td class="fw-bold">S/ ${parseFloat(item.total).toFixed(2)}</td>
        <td>
          <button class="btn btn-sm btn-danger" onclick="eliminarDelCarrito(${index})">
            <i class="ri-delete-bin-line"></i>
          </button>
        </td>
      </tr>
    `;
    tbody.append(fila);
  });

  $("#badgeCantidad").text(carrito.length);
  calcularTotales();
}

function cambiarCantidad(index, cambio) {
  const item = carrito[index];
  const nuevaCantidad = item.cantidad + cambio;

  if (nuevaCantidad <= 0) {
    eliminarDelCarrito(index);
    return;
  }

  if (nuevaCantidad > item.stockDisponible) {
    Swal.fire({
      icon: "warning",
      title: "Stock insuficiente",
      text: `Solo hay ${item.stockDisponible} unidades disponibles`,
    });
    return;
  }

  item.cantidad = nuevaCantidad;
  item.total = item.cantidad * item.precio;
  actualizarCarrito();
}

function actualizarCantidad(index, valor) {
  const item = carrito[index];
  const cantidad = parseInt(valor);

  if (isNaN(cantidad) || cantidad <= 0) {
    Swal.fire({
      icon: "warning",
      title: "Cantidad inválida",
      text: "Ingrese una cantidad válida",
    });
    actualizarCarrito();
    return;
  }

  if (cantidad > item.stockDisponible) {
    Swal.fire({
      icon: "warning",
      title: "Stock insuficiente",
      text: `Solo hay ${item.stockDisponible} unidades disponibles`,
    });
    actualizarCarrito();
    return;
  }

  item.cantidad = cantidad;
  item.total = item.cantidad * item.precio;
  actualizarCarrito();
}

function eliminarDelCarrito(index) {
  carrito.splice(index, 1);
  actualizarCarrito();
}

function calcularTotales() {
  const subTotal = carrito.reduce((sum, item) => sum + item.total, 0);
  const igv = subTotal * (porcentajeImpuesto / 100);
  const total = subTotal + igv;

  $("#txtSubTotal").val(subTotal.toFixed(2));
  $("#txtIGV").val(igv.toFixed(2));
  $("#txtTotal").val(total.toFixed(2));
}

function registrarVenta() {
  // Validaciones
  const tipoDoc = $("#cboTipoDocumentoVenta").val();
  const nombreCliente = $("#txtNombreCliente").val().trim();

  if (!tipoDoc) {
    Swal.fire({
      icon: "warning",
      title: "Campo requerido",
      text: "Seleccione el tipo de documento",
    });
    return;
  }

  if (!nombreCliente) {
    Swal.fire({
      icon: "warning",
      title: "Campo requerido",
      text: "Ingrese el nombre del cliente",
    });
    return;
  }

  if (carrito.length === 0) {
    Swal.fire({
      icon: "warning",
      title: "Carrito vacío",
      text: "Debe agregar al menos un producto",
    });
    return;
  }

  const subTotal = parseFloat($("#txtSubTotal").val());
  const igv = parseFloat($("#txtIGV").val());
  const total = parseFloat($("#txtTotal").val());

  const modelo = {
    idTipoDocumentoVenta: parseInt(tipoDoc),
    numeroDocumento: $("#txtNumeroDocumento").val().trim() || "",
    documentoCliente: $("#txtNumeroDocumento").val().trim() || "",
    nombreCliente: nombreCliente,
    subTotal: subTotal,
    impuestoTotal: igv,
    total: total,
    detalleVenta: carrito.map((item) => ({
      idProducto: item.idProducto,
      marcaProducto: item.codigoBarra,
      descripcionProducto: item.descripcion,
      categoriaProducto: "",
      cantidad: item.cantidad,
      precio: item.precio,
      total: item.total,
    })),
  };

  Swal.fire({
    title: "Procesando...",
    text: "Registrando venta",
    allowOutsideClick: false,
    didOpen: () => {
      Swal.showLoading();
    },
  });

  $.ajax({
    url: "/Venta/RegistrarVenta",
    type: "POST",
    contentType: "application/json",
    data: JSON.stringify(modelo),
    success: function (response) {
      if (response.estado === true) {
        Swal.fire({
          icon: "success",
          title: "¡Venta Registrada!",
          text: `Número de venta: ${response.objeto.numeroVenta}`,
          confirmButtonText: "Aceptar",
        }).then(() => {
          limpiarFormulario();
        });
      } else {
        Swal.fire({
          icon: "error",
          title: "Error",
          text: response.mensaje || "No se pudo registrar la venta",
        });
      }
    },
    error: function (xhr) {
      console.error("Error:", xhr);
      let mensaje = "Ocurrió un error al registrar la venta";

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

function limpiarFormulario() {
  $("#cboTipoDocumentoVenta").val("");
  $("#txtNumeroDocumento").val("");
  $("#txtNombreCliente").val("");
  $("#txtBuscarProducto").val("");
  $("#resultadosBusqueda").hide();
  carrito = [];
  actualizarCarrito();
}

function escaparTexto(texto) {
  return texto.replace(/'/g, "\\'").replace(/"/g, '\\"');
}
