using TiendaTecnologia.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
    {
        options.AddDefaultPolicy(policy =>
            {
                policy
                    .AllowAnyOrigin()
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            }
        );
    }
);

// ==========================================
// 10 PRODUCTOS DE TECNOLOGÍA
// ==========================================
var productos = new List<Producto>
{
    new Producto {
        id = 1,
        codigo = "T001",
        nombre = "Laptop ASUS VivoBook 15",
        categoria = "Laptops",
        presentacion = "Caja",
        tamano = "15.6 pulgadas",
        sabor = "Plata",
        precio = 2450.00,
        stock = 12,
        marca = "ASUS",
        ingrediente = "Intel Core i5, 16GB RAM, 512GB SSD",
        disponibilidad = "Disponible",
        descuento = 10,
        imagen = "https://images.unsplash.com/photo-1496181133206-80ce9b88a853",
        descripcion = "Laptop ligera ideal para estudio, oficina y multitarea."
    },
    new Producto {
        id = 2,
        codigo = "T002",
        nombre = "Mouse Gamer Logitech G502",
        categoria = "Periféricos",
        presentacion = "Caja",
        tamano = "Estándar",
        sabor = "Negro",
        precio = 220.00,
        stock = 30,
        marca = "Logitech",
        ingrediente = "Sensor HERO 25K, 11 botones programables, RGB",
        disponibilidad = "Disponible",
        descuento = 5,
        imagen = "https://images.unsplash.com/photo-1527814050087-3793815479db",
        descripcion = "Mouse ergonómico de alta precisión para gaming."
    },
    new Producto {
        id = 3,
        codigo = "T003",
        nombre = "Teclado Mecánico Redragon Kumara",
        categoria = "Periféricos",
        presentacion = "Caja",
        tamano = "TKL (80%)",
        sabor = "Negro",
        precio = 185.00,
        stock = 25,
        marca = "Redragon",
        ingrediente = "Switches Outemu Blue, retroiluminación RGB",
        disponibilidad = "Disponible",
        descuento = 0,
        imagen = "https://images.unsplash.com/photo-1587829741301-dc798b83add3",
        descripcion = "Teclado mecánico compacto resistente a salpicaduras."
    },
    new Producto {
        id = 4,
        codigo = "T004",
        nombre = "Monitor Samsung Odyssey G3 24\"",
        categoria = "Monitores",
        presentacion = "Caja",
        tamano = "24 pulgadas",
        sabor = "Negro",
        precio = 690.00,
        stock = 15,
        marca = "Samsung",
        ingrediente = "Panel VA, Full HD, 144Hz, 1ms FreeSync",
        disponibilidad = "Disponible",
        descuento = 10,
        imagen = "https://images.unsplash.com/photo-1527443224154-c4a3942d3acf",
        descripcion = "Monitor gamer fluido con bordes ultradelgados."
    },
    new Producto {
        id = 5,
        codigo = "T005",
        nombre = "Audífonos HyperX Cloud II",
        categoria = "Audio",
        presentacion = "Caja",
        tamano = "Over-Ear",
        sabor = "Negro/Rojo",
        precio = 340.00,
        stock = 20,
        marca = "HyperX",
        ingrediente = "Sonido envolvente 7.1, micrófono desmontable",
        disponibilidad = "Disponible",
        descuento = 5,
        imagen = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e",
        descripcion = "Audífonos con almohadillas de espuma viscoelástica."
    },
    new Producto {
        id = 6,
        codigo = "T006",
        nombre = "Smartphone Samsung Galaxy A55",
        categoria = "Smartphones",
        presentacion = "Caja",
        tamano = "6.6 pulgadas",
        sabor = "Azul oscuro",
        precio = 1550.00,
        stock = 18,
        marca = "Samsung",
        ingrediente = "Exynos 1480, 8GB RAM, 256GB, Cámara 50MP",
        disponibilidad = "Disponible",
        descuento = 8,
        imagen = "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9",
        descripcion = "Teléfono inteligente con pantalla Super AMOLED 120Hz."
    },
    new Producto {
        id = 7,
        codigo = "T007",
        nombre = "SSD NVMe Kingston NV2 1TB",
        categoria = "Almacenamiento",
        presentacion = "Blíster",
        tamano = "M.2 2280",
        sabor = "Azul",
        precio = 260.00,
        stock = 40,
        marca = "Kingston",
        ingrediente = "PCIe 4.0 NVMe, lectura hasta 3500 MB/s",
        disponibilidad = "Disponible",
        descuento = 0,
        imagen = "https://images.unsplash.com/photo-1597872200969-2b65d56bd16b",
        descripcion = "Unidad de estado sólido ultrarrápida para PC y laptop."
    },
    new Producto {
        id = 8,
        codigo = "T008",
        nombre = "Tarjeta Gráfica RTX 4060 8GB",
        categoria = "Componentes",
        presentacion = "Caja",
        tamano = "Dual Fan",
        sabor = "Negro",
        precio = 1490.00,
        stock = 8,
        marca = "MSI",
        ingrediente = "8GB GDDR6, Ray Tracing, DLSS 3",
        disponibilidad = "Disponible",
        descuento = 5,
        imagen = "https://images.unsplash.com/photo-1591488320449-011701bb6704",
        descripcion = "Tarjeta de video de última generación para juegos en 1080p/1440p."
    },
    new Producto {
        id = 9,
        codigo = "T009",
        nombre = "Router Wi-Fi 6 TP-Link Archer AX55",
        categoria = "Redes",
        presentacion = "Caja",
        tamano = "4 Antenas",
        sabor = "Negro",
        precio = 320.00,
        stock = 16,
        marca = "TP-Link",
        ingrediente = "AX3000 Dual Band, Gigabit, OFDMA",
        disponibilidad = "Disponible",
        descuento = 10,
        imagen = "https://images.unsplash.com/photo-1544197150-b99a580bb7a8",
        descripcion = "Router de alta velocidad para múltiples dispositivos conectados."
    },
    new Producto {
        id = 10,
        codigo = "T010",
        nombre = "Webcam Logitech C920s Pro HD",
        categoria = "Accesorios",
        presentacion = "Caja",
        tamano = "Compacto",
        sabor = "Negro",
        precio = 290.00,
        stock = 22,
        marca = "Logitech",
        ingrediente = "Full HD 1080p, 30fps, tapa de privacidad, doble micrófono",
        disponibilidad = "Disponible",
        descuento = 0,
        imagen = "https://images.unsplash.com/photo-1587826080692-f439cd0b70da",
        descripcion = "Cámara web ideal para videollamadas y streaming."
    }
};

// ==========================================
// 10 CATEGORÍAS DE TECNOLOGÍA
// ==========================================
var categorias = new List<Categoria>
{
    new Categoria { id = 1, nombre = "Laptops", descripcion = "Laptops para oficina, estudio y gaming.", activa = true },
    new Categoria { id = 2, nombre = "Periféricos", descripcion = "Teclados, mouses y controladores.", activa = true },
    new Categoria { id = 3, nombre = "Monitores", descripcion = "Monitores profesionales y de alta tasa de refresco.", activa = true },
    new Categoria { id = 4, nombre = "Audio", descripcion = "Audífonos, micrófonos y parlantes.", activa = true },
    new Categoria { id = 5, nombre = "Smartphones", descripcion = "Teléfonos inteligentes de diversas gamas.", activa = true },
    new Categoria { id = 6, nombre = "Almacenamiento", descripcion = "Discos SSD, HDD y memorias USB.", activa = true },
    new Categoria { id = 7, nombre = "Componentes", descripcion = "Tarjetas gráficas, procesadores, placas y RAM.", activa = true },
    new Categoria { id = 8, nombre = "Redes", descripcion = "Routers, repetidores y switches Wi-Fi.", activa = true },
    new Categoria { id = 9, nombre = "Accesorios", descripcion = "Webcams, cables, adaptadores y soportes.", activa = true },
    new Categoria { id = 10, nombre = "Tablets", descripcion = "Tablets para diseño, lectura y productividad.", activa = true }
};

// ==========================================
// 10 CLIENTES
// ==========================================
var clientes = new List<Cliente>
{
    new Cliente { id = 1, nombre = "María", apellido = "García", telefono = "987654321", correo = "maria.garcia@gmail.com", direccion = "Av. Giráldez 450, Huancayo" },
    new Cliente { id = 2, nombre = "Carlos", apellido = "Flores", telefono = "986123456", correo = "carlos.flores@gmail.com", direccion = "Jr. Nemesio Raez 310, El Tambo" },
    new Cliente { id = 3, nombre = "Andrea", apellido = "Quispe", telefono = "985789456", correo = "andrea.quispe@gmail.com", direccion = "Av. Real 820, Huancayo" },
    new Cliente { id = 4, nombre = "Luis", apellido = "Mendoza", telefono = "984112233", correo = "luis.mendoza@outlook.com", direccion = "Calle Real 1120, Chilca" },
    new Cliente { id = 5, nombre = "Valeria", apellido = "Rojas", telefono = "983445566", correo = "valeria.rojas@gmail.com", direccion = "Av. Mariscal Castilla 1540, El Tambo" },
    new Cliente { id = 6, nombre = "Jorge", apellido = "Salazar", telefono = "982778899", correo = "jorge.salazar@gmail.com", direccion = "Jr. Puno 540, Huancayo" },
    new Cliente { id = 7, nombre = "Sofía", apellido = "Huamán", telefono = "981990011", correo = "sofia.huaman@hotmail.com", direccion = "Av. Ferrocarril 980, Huancayo" },
    new Cliente { id = 8, nombre = "Diego", apellido = "Paredes", telefono = "980223344", correo = "diego.paredes@gmail.com", direccion = "Urb. San Carlos Mz B Lt 4, Huancayo" },
    new Cliente { id = 9, nombre = "Camila", apellido = "Vargas", telefono = "979556677", correo = "camila.vargas@gmail.com", direccion = "Av. La Marina 210, El Tambo" },
    new Cliente { id = 10, nombre = "Fernando", apellido = "Castro", telefono = "978889900", correo = "fernando.castro@gmail.com", direccion = "Jr. Ayacucho 345, Huancayo" }
};

// ==========================================
// 10 PEDIDOS
// ==========================================
var pedidos = new List<Pedido>
{
    new Pedido { id = 1, clienteId = 1, fecha = DateTime.Now.AddDays(-9), total = 2670.00, estado = "Entregado" },
    new Pedido { id = 2, clienteId = 2, fecha = DateTime.Now.AddDays(-8), total = 525.00, estado = "Entregado" },
    new Pedido { id = 3, clienteId = 3, fecha = DateTime.Now.AddDays(-7), total = 690.00, estado = "Entregado" },
    new Pedido { id = 4, clienteId = 4, fecha = DateTime.Now.AddDays(-6), total = 1550.00, estado = "Entregado" },
    new Pedido { id = 5, clienteId = 5, fecha = DateTime.Now.AddDays(-5), total = 520.00, estado = "Enviado" },
    new Pedido { id = 6, clienteId = 6, fecha = DateTime.Now.AddDays(-4), total = 1490.00, estado = "Enviado" },
    new Pedido { id = 7, clienteId = 7, fecha = DateTime.Now.AddDays(-3), total = 610.00, estado = "Procesando" },
    new Pedido { id = 8, clienteId = 8, fecha = DateTime.Now.AddDays(-2), total = 440.00, estado = "Pendiente" },
    new Pedido { id = 9, clienteId = 9, fecha = DateTime.Now.AddDays(-1), total = 2450.00, estado = "Pendiente" },
    new Pedido { id = 10, clienteId = 10, fecha = DateTime.Now, total = 340.00, estado = "Pendiente" }
};

// ==========================================
// 10 DETALLES DE PEDIDO (Coherentes con los totales)
// ==========================================
var detallesPedido = new List<DetallePedido>
{
    new DetallePedido { id = 1, pedidoId = 1, productoId = 1, cantidad = 1, precio = 2450.00, subtotal = 2450.00 },
    new DetallePedido { id = 2, pedidoId = 1, productoId = 2, cantidad = 1, precio = 220.00, subtotal = 220.00 },
    new DetallePedido { id = 3, pedidoId = 2, productoId = 3, cantidad = 1, precio = 185.00, subtotal = 185.00 },
    new DetallePedido { id = 4, pedidoId = 2, productoId = 5, cantidad = 1, precio = 340.00, subtotal = 340.00 },
    new DetallePedido { id = 5, pedidoId = 3, productoId = 4, cantidad = 1, precio = 690.00, subtotal = 690.00 },
    new DetallePedido { id = 6, pedidoId = 4, productoId = 6, cantidad = 1, precio = 1550.00, subtotal = 1550.00 },
    new DetallePedido { id = 7, pedidoId = 5, productoId = 7, cantidad = 2, precio = 260.00, subtotal = 520.00 },
    new DetallePedido { id = 8, pedidoId = 6, productoId = 8, cantidad = 1, precio = 1490.00, subtotal = 1490.00 },
    new DetallePedido { id = 9, pedidoId = 7, productoId = 9, cantidad = 1, precio = 320.00, subtotal = 320.00 },
    new DetallePedido { id = 10, pedidoId = 7, productoId = 10, cantidad = 1, precio = 290.00, subtotal = 290.00 }
};

var app = builder.Build();
app.UseCors();

app.MapGet("/", () =>
{
    return "API Tienda de Tecnología funcionando";
});

// ==========================================
// ENDPOINTS REST PARA PRODUCTOS
// ==========================================
app.MapGet("/api/productos", () =>
{
    return Results.Ok(productos);
});

app.MapGet("/api/productos/{id}", (int id) =>
{
    var producto = productos.FirstOrDefault(p => p.id == id);

    if (producto == null)
    {
        return Results.NotFound(new { mensaje = "Producto no encontrado" });
    }

    return Results.Ok(producto);
});

app.MapPost("/api/productos", (Producto nuevoProducto) =>
{
    int nuevoId = productos.Count == 0
        ? 1
        : productos.Max(p => p.id) + 1;

    nuevoProducto.id = nuevoId;
    productos.Add(nuevoProducto);

    return Results.Created(
        $"/api/productos/{nuevoProducto.id}",
        nuevoProducto
    );
});

app.MapPut("/api/productos/{id}", (int id, Producto productoActualizado) =>
{
    var producto = productos.FirstOrDefault(p => p.id == id);

    if (producto == null)
    {
        return Results.NotFound(new { mensaje = "Producto no encontrado" });
    }

    producto.codigo = productoActualizado.codigo;
    producto.nombre = productoActualizado.nombre;
    producto.categoria = productoActualizado.categoria;
    producto.presentacion = productoActualizado.presentacion;
    producto.tamano = productoActualizado.tamano;
    producto.sabor = productoActualizado.sabor;
    producto.precio = productoActualizado.precio;
    producto.stock = productoActualizado.stock;
    producto.marca = productoActualizado.marca;
    producto.ingrediente = productoActualizado.ingrediente;
    producto.disponibilidad = productoActualizado.disponibilidad;
    producto.descuento = productoActualizado.descuento;
    producto.imagen = productoActualizado.imagen;
    producto.descripcion = productoActualizado.descripcion;

    return Results.Ok(producto);
});

app.MapDelete("/api/productos/{id}", (int id) =>
{
    var producto = productos.FirstOrDefault(p => p.id == id);

    if (producto == null)
    {
        return Results.NotFound(new { mensaje = "Producto no encontrado" });
    }

    productos.Remove(producto);
    return Results.Ok(new { mensaje = "Producto eliminado" });
});

// ==========================================
// ENDPOINTS REST PARA CATEGORÍAS
// ==========================================
app.MapGet("/api/categorias", () =>
{
    return Results.Ok(categorias);
});

app.MapGet("/api/categorias/{id}", (int id) =>
{
    var categoria = categorias.FirstOrDefault(c => c.id == id);

    if (categoria == null)
    {
        return Results.NotFound(new { mensaje = "Categoría no encontrada" });
    }

    return Results.Ok(categoria);
});

app.MapPost("/api/categorias", (Categoria nuevaCategoria) =>
{
    int nuevoId = categorias.Count == 0 ? 1 : categorias.Max(c => c.id) + 1;
    nuevaCategoria.id = nuevoId;
    categorias.Add(nuevaCategoria);

    return Results.Created($"/api/categorias/{nuevaCategoria.id}", nuevaCategoria);
});

app.MapPut("/api/categorias/{id}", (int id, Categoria categoriaActualizada) =>
{
    var categoria = categorias.FirstOrDefault(c => c.id == id);
    if (categoria == null)
    {
        return Results.NotFound(new { mensaje = "Categoría no encontrada" });
    }

    categoria.nombre = categoriaActualizada.nombre;
    categoria.descripcion = categoriaActualizada.descripcion;
    categoria.activa = categoriaActualizada.activa;

    return Results.Ok(categoria);
});

app.MapDelete("/api/categorias/{id}", (int id) =>
{
    var categoria = categorias.FirstOrDefault(c => c.id == id);
    if (categoria == null)
    {
        return Results.NotFound(new { mensaje = "Categoría no encontrada" });
    }

    categorias.Remove(categoria);
    return Results.Ok(new { mensaje = "Categoría eliminada" });
});

// ==========================================
// ENDPOINTS REST PARA CLIENTES
// ==========================================
app.MapGet("/api/clientes", () =>
{
    return Results.Ok(clientes);
});

app.MapGet("/api/clientes/{id}", (int id) =>
{
    var cliente = clientes.FirstOrDefault(c => c.id == id);

    if (cliente == null)
    {
        return Results.NotFound(new { mensaje = "Cliente no encontrado" });
    }

    return Results.Ok(cliente);
});

app.MapPost("/api/clientes", (Cliente nuevoCliente) =>
{
    int nuevoId = clientes.Count == 0 ? 1 : clientes.Max(c => c.id) + 1;
    nuevoCliente.id = nuevoId;
    clientes.Add(nuevoCliente);

    return Results.Created($"/api/clientes/{nuevoCliente.id}", nuevoCliente);
});

app.MapPut("/api/clientes/{id}", (int id, Cliente clienteActualizado) =>
{
    var cliente = clientes.FirstOrDefault(c => c.id == id);
    if (cliente == null)
    {
        return Results.NotFound(new { mensaje = "Cliente no encontrado" });
    }

    cliente.nombre = clienteActualizado.nombre;
    cliente.apellido = clienteActualizado.apellido;
    cliente.telefono = clienteActualizado.telefono;
    cliente.correo = clienteActualizado.correo;
    cliente.direccion = clienteActualizado.direccion;

    return Results.Ok(cliente);
});

app.MapDelete("/api/clientes/{id}", (int id) =>
{
    var cliente = clientes.FirstOrDefault(c => c.id == id);
    if (cliente == null)
    {
        return Results.NotFound(new { mensaje = "Cliente no encontrado" });
    }

    clientes.Remove(cliente);
    return Results.Ok(new { mensaje = "Cliente eliminado" });
});

// ==========================================
// ENDPOINTS REST PARA PEDIDOS
// ==========================================
app.MapGet("/api/pedidos", () =>
{
    return Results.Ok(pedidos);
});

app.MapGet("/api/pedidos/{id}", (int id) =>
{
    var pedido = pedidos.FirstOrDefault(p => p.id == id);

    if (pedido == null)
    {
        return Results.NotFound(new { mensaje = "Pedido no encontrado" });
    }

    return Results.Ok(pedido);
});

app.MapPost("/api/pedidos", (Pedido nuevoPedido) =>
{
    int nuevoId = pedidos.Count == 0 ? 1 : pedidos.Max(p => p.id) + 1;
    nuevoPedido.id = nuevoId;

    if (nuevoPedido.fecha == default)
    {
        nuevoPedido.fecha = DateTime.Now;
    }

    pedidos.Add(nuevoPedido);

    return Results.Created($"/api/pedidos/{nuevoPedido.id}", nuevoPedido);
});

app.MapPut("/api/pedidos/{id}", (int id, Pedido pedidoActualizado) =>
{
    var pedido = pedidos.FirstOrDefault(p => p.id == id);
    if (pedido == null)
    {
        return Results.NotFound(new { mensaje = "Pedido no encontrado" });
    }

    pedido.clienteId = pedidoActualizado.clienteId;
    pedido.fecha = pedidoActualizado.fecha;
    pedido.total = pedidoActualizado.total;
    pedido.estado = pedidoActualizado.estado;

    return Results.Ok(pedido);
});

app.MapDelete("/api/pedidos/{id}", (int id) =>
{
    var pedido = pedidos.FirstOrDefault(p => p.id == id);
    if (pedido == null)
    {
        return Results.NotFound(new { mensaje = "Pedido no encontrado" });
    }

    detallesPedido.RemoveAll(d => d.pedidoId == id);
    pedidos.Remove(pedido);

    return Results.Ok(new { mensaje = "Pedido y sus detalles eliminados" });
});

// ==========================================
// ENDPOINT DETALLE PEDIDO
// ==========================================
app.MapGet("/api/pedidos/{id}/detalle", (int id) =>
{
    var pedido = pedidos.FirstOrDefault(p => p.id == id);

    if (pedido == null)
    {
        return Results.NotFound(new { mensaje = "Pedido no encontrado" });
    }

    var detalles = detallesPedido
        .Where(d => d.pedidoId == id)
        .ToList();

    return Results.Ok(detalles);
});

var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
app.Run($"http://0.0.0.0:{port}");