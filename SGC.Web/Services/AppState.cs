using SGC.Web.Models;

namespace SGC.Web.Services;

public class AppState
{
    private readonly DatabaseService _db;

    public Usuario? UsuarioActual { get; private set; }
    public bool EstaAutenticado => UsuarioActual != null;
    public event Action? OnChange;

    public List<Usuario> Usuarios { get; } = new();
    public List<Producto> Productos { get; } = new();
    public List<Cotizacion> Cotizaciones { get; } = new();

    public AppState(DatabaseService db)
    {
        _db = db;
        if (db.Enabled)
        {
            // Producción: datos compartidos y persistentes en PostgreSQL.
            db.SeedIfEmpty();
            Usuarios.AddRange(db.LoadUsuarios());
            Productos.AddRange(db.LoadProductos());
            Cotizaciones.AddRange(db.LoadCotizaciones());
        }
        else
        {
            // Respaldo local (sin DATABASE_URL): datos de ejemplo en memoria.
            Usuarios.AddRange(SeedData.Usuarios());
            Productos.AddRange(SeedData.Productos());
            Cotizaciones.AddRange(SeedData.Cotizaciones());
        }
    }

    public (bool ok, string? error) Login(string usuario, string clave)
    {
        var u = Usuarios.FirstOrDefault(x => x.UsuarioLogin.Equals(usuario, StringComparison.OrdinalIgnoreCase) && x.Clave == clave);
        if (u == null) return (false, "Usuario o contraseña incorrectos.");
        UsuarioActual = u;
        Notify();
        return (true, null);
    }

    public void Logout()
    {
        UsuarioActual = null;
        Notify();
    }

    public Producto? GetProducto(int id) => Productos.FirstOrDefault(p => p.Id == id);

    public void GuardarProducto(Producto p)
    {
        var existing = Productos.FirstOrDefault(x => x.Id == p.Id);
        if (existing == null)
        {
            p.Id = Productos.Count == 0 ? 1 : Productos.Max(x => x.Id) + 1;
            Productos.Add(p);
            _db.UpsertProducto(p);
        }
        else
        {
            existing.Nombre = p.Nombre;
            existing.Categoria = p.Categoria;
            existing.Medidas = p.Medidas;
            existing.PrecioBase = p.PrecioBase;
            existing.DiasFabricacion = p.DiasFabricacion;
            existing.Publicado = p.Publicado;
            existing.ImagenUrl = p.ImagenUrl;
            existing.Descripcion = p.Descripcion;
            existing.TipoMadera = p.TipoMadera;
            existing.Material = p.Material;
            existing.Acabado = p.Acabado;
            existing.HerrajesObservaciones = p.HerrajesObservaciones;
            _db.UpsertProducto(existing);
        }
        Notify();
    }

    public void EliminarProducto(int id)
    {
        var p = Productos.FirstOrDefault(x => x.Id == id);
        if (p != null)
        {
            Productos.Remove(p);
            _db.DeleteProducto(id);
        }
        Notify();
    }

    public Cotizacion CrearCotizacion(string cliente, List<ItemCotizacion> items, string nota)
    {
        var c = new Cotizacion
        {
            Id = Cotizaciones.Count == 0 ? 1001 : Cotizaciones.Max(x => x.Id) + 1,
            Cliente = cliente,
            Fecha = DateTime.Today,
            Estado = "Pendiente",
            Anticipo = 0,      // definido por el dueño
            Descuento = 0,
            TiempoEntregaDias = null,
            Nota = nota,
            Items = items.Select(i => new ItemCotizacion {
                ProductoId=i.ProductoId, Nombre=i.Nombre, Medidas=i.Medidas, Cantidad=i.Cantidad,
                PrecioUnitario=i.PrecioUnitario, DiasUnitarios=i.DiasUnitarios, Acabado=i.Acabado,
                RecargoExtras=i.RecargoExtras, DiasExtra=i.DiasExtra
            }).ToList()
        };
        Cotizaciones.Insert(0, c);
        _db.InsertCotizacion(c);
        Notify();
        return c;
    }

    public void ActualizarCotizacion(Cotizacion c)
    {
        var existing = Cotizaciones.FirstOrDefault(x => x.Id == c.Id);
        if (existing == null) return;
        existing.Estado = c.Estado;
        existing.Anticipo = c.Anticipo < 0 ? 0 : c.Anticipo;
        existing.Descuento = c.Descuento < 0 ? 0 : c.Descuento;
        existing.TiempoEntregaDias = c.TiempoEntregaDias.HasValue && c.TiempoEntregaDias.Value > 0 ? c.TiempoEntregaDias : null;
        existing.Nota = c.Nota ?? "";
        _db.UpdateCotizacion(existing);
        Notify();
    }

    public void Notify() => OnChange?.Invoke();
}