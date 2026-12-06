namespace SGC.Web.Models;

public enum Rol { Dueno, Cliente }

public record Usuario(string Nombre, string UsuarioLogin, string Clave, Rol Rol);

public class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Categoria { get; set; } = "Mesas";
    public string Medidas { get; set; } = "";
    public decimal PrecioBase { get; set; }
    public int DiasFabricacion { get; set; }
    public bool Publicado { get; set; } = true;
    public string? ImagenUrl { get; set; }

    // Especificaciones (para ficha desplegable / futuro Supabase)
    public string Descripcion { get; set; } = "";
    public string TipoMadera { get; set; } = "";
    public string Material { get; set; } = "";
    public string Acabado { get; set; } = "";
    public string HerrajesObservaciones { get; set; } = "";
}

public class ItemCotizacion
{
    public int ProductoId { get; set; }
    public string Nombre { get; set; } = "";
    public string Medidas { get; set; } = "";
    public int Cantidad { get; set; } = 1;
    public decimal PrecioUnitario { get; set; }
    public int DiasUnitarios { get; set; }
    public string Acabado { get; set; } = "Barniz mate";
    public decimal RecargoExtras { get; set; }
    public int DiasExtra { get; set; }
    public decimal Subtotal => (PrecioUnitario + RecargoExtras) * Cantidad;
}

public class Cotizacion
{
    public int Id { get; set; }
    public string Cliente { get; set; } = "";
    public DateTime Fecha { get; set; } = DateTime.Today;
    public string Estado { get; set; } = "Pendiente"; // Pendiente, En fabricación, Lista para entrega, Rechazada
    public decimal Anticipo { get; set; }
    public decimal Descuento { get; set; }
    public int? TiempoEntregaDias { get; set; }
    public string Nota { get; set; } = "";
    public List<ItemCotizacion> Items { get; set; } = new();
    public decimal Subtotal => Items.Sum(i => i.Subtotal);
    public decimal Total => Math.Max(0, Subtotal - Descuento);
    public decimal Saldo => Total - Anticipo; // compatibilidad interna (total - anticipo)
    public int DiasEstimados => TiempoEntregaDias ?? (Items.Count == 0 ? 0 : Items.Max(i => i.DiasUnitarios + i.DiasExtra));
}


