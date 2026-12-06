using SGC.Web.Models;

namespace SGC.Web.Services;

/// <summary>
/// Datos de ejemplo (seed) usados por AppState cuando no hay DATABASE_URL
/// y para poblar PostgreSQL la primera vez que arranca en producción.
/// </summary>
internal static class SeedData
{
    public static List<Usuario> Usuarios() => new()
    {
        new Usuario("Dueño / Carpintero", "dueno", "1234", Rol.Dueno),
        new Usuario("Cliente", "cliente", "1234", Rol.Cliente)
    };

    public static List<Producto> Productos() => new()
    {
        new Producto{
            Id=1, Nombre="Mesa de comedor familiar", Categoria="Mesas", Medidas="180 x 90 x 75 cm",
            PrecioBase=3500, DiasFabricacion=10, Publicado=true,
            ImagenUrl="https://images.unsplash.com/photo-1617806118233-18e1de247200?w=600&q=80&auto=format&fit=crop",
            Descripcion="Mesa rectangular para 6 personas, con diseño robusto y líneas sencillas que resaltan la veta de la madera. Ideal para comedor familiar de uso diario.",
            TipoMadera="Mara",
            Material="Madera mara (tablero y patas) con refuerzo interno en pino seleccionado.",
            Acabado="Barniz mate o brillante, sellador antihumedad. Colores disponibles: natural, nogal, roble oscuro.",
            HerrajesObservaciones="Tornillería reforzada y niveladores de goma en patas. Incluye armado en sitio. Entrega coordinada en 10 días hábiles."
        },
        new Producto{
            Id=2, Nombre="Silla artesanal", Categoria="Sillas", Medidas="45 x 45 x 90 cm",
            PrecioBase=650, DiasFabricacion=4, Publicado=true,
            ImagenUrl="https://images.unsplash.com/photo-1503602642458-232111445657?w=600&q=80&auto=format&fit=crop",
            Descripcion="Silla de comedor con respaldo ergonómico y asiento cómodo. Diseño artesanal que combina con mesas de estilo clásico o moderno.",
            TipoMadera="Roble",
            Material="Estructura en madera de roble maciza; asiento en tablero MDF de 18 mm.",
            Acabado="Barniz mate al tacto, protección contra manchas. Colores disponibles: natural, miel, nogal.",
            HerrajesObservaciones="Uniones encoladas y atornilladas para mayor durabilidad. Patines antideslizantes incluidos. Precio por unidad."
        },
        new Producto{
            Id=3, Nombre="Ropero 3 puertas", Categoria="Roperos", Medidas="180 x 55 x 200 cm",
            PrecioBase=5200, DiasFabricacion=15, Publicado=true,
            ImagenUrl="https://images.unsplash.com/photo-1595428774223-ef52624120d2?w=600&q=80&auto=format&fit=crop",
            Descripcion="Ropero amplio con 3 cuerpos, barra de colgado y estantes internos. Aprovecha el espacio vertical y mantiene la ropa organizada.",
            TipoMadera="Melamina MDF",
            Material="Melamina de 18 mm (cuerpo) y tablero MDF para frentes; respaldo de 6 mm.",
            Acabado="Melamina texturizada o lisa. Colores disponibles: blanco, roble, nogal, gris humo.",
            HerrajesObservaciones="Bisagras de cierre suave, tiradores metálicos y rieles firmes. Incluye instalación y ajuste de puertas en domicilio."
        },
        new Producto{
            Id=4, Nombre="Estante flotante", Categoria="Estantes", Medidas="80 x 25 x 20 cm",
            PrecioBase=280, DiasFabricacion=2, Publicado=true,
            ImagenUrl="https://images.unsplash.com/photo-1594026112284-02bb6f3352fe?w=600&q=80&auto=format&fit=crop",
            Descripcion="Repisa flotante minimalista para sala, dormitorio u oficina. Perfecta para decorar y organizar objetos ligeros.",
            TipoMadera="Pino tratado",
            Material="MDF de 25 mm con alma reforzada y soporte interno metálico.",
            Acabado="Lacado/barniz sellado. Colores disponibles: natural, blanco, nogal, negro mate.",
            HerrajesObservaciones="Incluye kit de anclaje a pared (tornillos y tarugos). Capacidad recomendada: hasta 10 kg. Instalación opcional."
        },
        new Producto{
            Id=5, Nombre="Mueble personalizado", Categoria="Personalizado", Medidas="A medida",
            PrecioBase=0, DiasFabricacion=0, Publicado=true,
            ImagenUrl=null,
            Descripcion="Diseñamos y fabricamos el mueble que necesitas según tu espacio: cocina, closet, escritorio, recepción u otro proyecto especial.",
            TipoMadera="A elección",
            Material="A definir según proyecto (mara, pino, melamina, MDF o combinación).",
            Acabado="A elección: barniz mate/brillante, laca o melamina. Colores y textura según catálogo disponible.",
            HerrajesObservaciones="Herrajes según diseño (bisagras, rieles, tiradores, cerraduras). Cotización incluye medidas, material y tiempo estimado de entrega."
        }
    };

    public static List<Cotizacion> Cotizaciones() => new()
    {
        new Cotizacion{
            Id=1001, Cliente="Cliente", Fecha=DateTime.Today.AddDays(-2), Estado="Pendiente", Anticipo=1000, Nota="Entrega en zona central.",
            Items = new List<ItemCotizacion>{
                new ItemCotizacion{ ProductoId=1, Nombre="Mesa de comedor familiar", Medidas="180 x 90 x 75 cm", Cantidad=1, PrecioUnitario=3500, DiasUnitarios=10, Acabado="Barniz brillante", RecargoExtras=250, DiasExtra=1 },
                new ItemCotizacion{ ProductoId=2, Nombre="Silla artesanal", Medidas="45 x 45 x 90 cm", Cantidad=4, PrecioUnitario=650, DiasUnitarios=4, Acabado="Barniz mate", RecargoExtras=0, DiasExtra=0 }
            }
        },
        new Cotizacion{
            Id=1002, Cliente="María López", Fecha=DateTime.Today.AddDays(-10), Estado="En fabricación", Anticipo=2600, Nota="Ropero para dormitorio principal.",
            Items = new List<ItemCotizacion>{
                new ItemCotizacion{ ProductoId=3, Nombre="Ropero 3 puertas", Medidas="180 x 55 x 200 cm", Cantidad=1, PrecioUnitario=5200, DiasUnitarios=15, Acabado="Melamina", RecargoExtras=300, DiasExtra=2 }
            }
        }
    };
}