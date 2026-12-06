using System.Text.Json;
using Npgsql;
using SGC.Web.Models;

namespace SGC.Web.Services;

/// <summary>
/// Servicio de datos respaldado por PostgreSQL (Supabase/Render/Railway).
/// Se activa solo si existe la variable de entorno DATABASE_URL. Si no existe,
/// AppState mantiene el almacenamiento local en memoria como respaldo.
/// </summary>
public sealed class DatabaseService
{
    private readonly string? _connectionString;
    private static int _seeded; // 0 = pendiente, 1 = ya sembrado

    public bool Enabled => !string.IsNullOrWhiteSpace(_connectionString);

    public DatabaseService()
    {
        _connectionString = Environment.GetEnvironmentVariable("DATABASE_URL");
        if (Enabled)
            EnsureSchema();
    }

    private NpgsqlConnection Open()
    {
        var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        return conn;
    }

    private const string SchemaSql = """
        CREATE TABLE IF NOT EXISTS usuarios (
            id serial PRIMARY KEY,
            nombre text NOT NULL,
            usuario_login text NOT NULL UNIQUE,
            clave text NOT NULL,
            rol text NOT NULL
        );
        CREATE TABLE IF NOT EXISTS productos (
            id serial PRIMARY KEY,
            nombre text NOT NULL,
            categoria text NOT NULL,
            medidas text,
            precio_base numeric NOT NULL DEFAULT 0,
            dias_fabricacion integer NOT NULL DEFAULT 0,
            publicado boolean NOT NULL DEFAULT true,
            imagen_url text,
            descripcion text,
            tipo_madera text,
            material text,
            acabado text,
            herrajes_observaciones text
        );
        CREATE TABLE IF NOT EXISTS cotizaciones (
            id serial PRIMARY KEY,
            cliente text NOT NULL,
            fecha date NOT NULL,
            estado text NOT NULL,
            anticipo numeric NOT NULL DEFAULT 0,
            descuento numeric NOT NULL DEFAULT 0,
            tiempo_entrega_dias integer,
            nota text,
            items jsonb NOT NULL DEFAULT '[]'::jsonb
        );
        """;

    private void EnsureSchema()
    {
        using var conn = Open();
        using var cmd = new NpgsqlCommand(SchemaSql, conn);
        cmd.ExecuteNonQuery();
    }

    private static long Count(NpgsqlConnection conn, string table)
    {
        using var cmd = new NpgsqlCommand($"SELECT COUNT(*) FROM {table}", conn);
        return (long)(cmd.ExecuteScalar() ?? 0L);
    }

    /// <summary>Puebla las tablas con los datos de ejemplo solo si están vacías.</summary>
    public void SeedIfEmpty()
    {
        if (!Enabled) return;
        if (Interlocked.Exchange(ref _seeded, 1) == 1) return;

        using var conn = Open();

        if (Count(conn, "usuarios") == 0)
        {
            foreach (var u in SeedData.Usuarios())
            {
                using var cmd = new NpgsqlCommand(
                    "INSERT INTO usuarios (id, nombre, usuario_login, clave, rol) VALUES (@id, @n, @l, @c, @r)",
                    conn)
                {
                    Parameters =
                    {
                        new("id", u.UsuarioLogin == "dueno" ? 1 : 2),
                        new("n", u.Nombre),
                        new("l", u.UsuarioLogin),
                        new("c", u.Clave),
                        new("r", u.Rol.ToString())
                    }
                };
                cmd.ExecuteNonQuery();
            }
        }

        if (Count(conn, "productos") == 0)
        {
            foreach (var p in SeedData.Productos())
                UpsertProducto(conn, p);
        }

        if (Count(conn, "cotizaciones") == 0)
        {
            foreach (var c in SeedData.Cotizaciones())
                InsertCotizacion(conn, c);
        }
    }

    public List<Usuario> LoadUsuarios()
    {
        var list = new List<Usuario>();
        using var conn = Open();
        using var cmd = new NpgsqlCommand(
            "SELECT id, nombre, usuario_login, clave, rol FROM usuarios ORDER BY id", conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Usuario(
                r.GetString(1),
                r.GetString(2),
                r.GetString(3),
                Enum.Parse<Rol>(r.GetString(4))));
        }
        return list;
    }

    public List<Producto> LoadProductos()
    {
        var list = new List<Producto>();
        using var conn = Open();
        using var cmd = new NpgsqlCommand(
            "SELECT id, nombre, categoria, medidas, precio_base, dias_fabricacion, publicado, imagen_url, descripcion, tipo_madera, material, acabado, herrajes_observaciones FROM productos ORDER BY id",
            conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Producto
            {
                Id = r.GetInt32(0),
                Nombre = r.GetString(1),
                Categoria = r.GetString(2),
                Medidas = r.IsDBNull(3) ? "" : r.GetString(3),
                PrecioBase = r.GetDecimal(4),
                DiasFabricacion = r.GetInt32(5),
                Publicado = r.GetBoolean(6),
                ImagenUrl = r.IsDBNull(7) ? null : r.GetString(7),
                Descripcion = r.IsDBNull(8) ? "" : r.GetString(8),
                TipoMadera = r.IsDBNull(9) ? "" : r.GetString(9),
                Material = r.IsDBNull(10) ? "" : r.GetString(10),
                Acabado = r.IsDBNull(11) ? "" : r.GetString(11),
                HerrajesObservaciones = r.IsDBNull(12) ? "" : r.GetString(12)
            });
        }
        return list;
    }

    public List<Cotizacion> LoadCotizaciones()
    {
        var list = new List<Cotizacion>();
        using var conn = Open();
        using var cmd = new NpgsqlCommand(
            "SELECT id, cliente, fecha, estado, anticipo, descuento, tiempo_entrega_dias, nota, items FROM cotizaciones ORDER BY id DESC",
            conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            var itemsJson = r.IsDBNull(8) ? "[]" : r.GetString(8);
            var items = JsonSerializer.Deserialize<List<ItemCotizacion>>(itemsJson) ?? new();
            list.Add(new Cotizacion
            {
                Id = r.GetInt32(0),
                Cliente = r.GetString(1),
                Fecha = r.GetDateTime(2),
                Estado = r.GetString(3),
                Anticipo = r.GetDecimal(4),
                Descuento = r.GetDecimal(5),
                TiempoEntregaDias = r.IsDBNull(6) ? null : r.GetInt32(6),
                Nota = r.IsDBNull(7) ? "" : r.GetString(7),
                Items = items
            });
        }
        return list;
    }

    public void UpsertProducto(Producto p)
    {
        if (!Enabled) return;
        using var conn = Open();
        UpsertProducto(conn, p);
    }

    private static void UpsertProducto(NpgsqlConnection conn, Producto p)
    {
        using var cmd = new NpgsqlCommand(
            """
            INSERT INTO productos (id, nombre, categoria, medidas, precio_base, dias_fabricacion, publicado, imagen_url, descripcion, tipo_madera, material, acabado, herrajes_observaciones)
            VALUES (@id, @n, @cat, @m, @pb, @df, @pub, @img, @desc, @tm, @mat, @ac, @her)
            ON CONFLICT (id) DO UPDATE SET
                nombre = EXCLUDED.nombre,
                categoria = EXCLUDED.categoria,
                medidas = EXCLUDED.medidas,
                precio_base = EXCLUDED.precio_base,
                dias_fabricacion = EXCLUDED.dias_fabricacion,
                publicado = EXCLUDED.publicado,
                imagen_url = EXCLUDED.imagen_url,
                descripcion = EXCLUDED.descripcion,
                tipo_madera = EXCLUDED.tipo_madera,
                material = EXCLUDED.material,
                acabado = EXCLUDED.acabado,
                herrajes_observaciones = EXCLUDED.herrajes_observaciones
            """,
            conn)
        {
            Parameters =
            {
                new("id", p.Id),
                new("n", p.Nombre),
                new("cat", p.Categoria),
                new("m", p.Medidas ?? ""),
                new("pb", p.PrecioBase),
                new("df", p.DiasFabricacion),
                new("pub", p.Publicado),
                new("img", (object?)p.ImagenUrl ?? DBNull.Value),
                new("desc", p.Descripcion ?? ""),
                new("tm", p.TipoMadera ?? ""),
                new("mat", p.Material ?? ""),
                new("ac", p.Acabado ?? ""),
                new("her", p.HerrajesObservaciones ?? "")
            }
        };
        cmd.ExecuteNonQuery();
    }

    public void DeleteProducto(int id)
    {
        if (!Enabled) return;
        using var conn = Open();
        using var cmd = new NpgsqlCommand("DELETE FROM productos WHERE id = @id", conn)
        {
            Parameters = { new("id", id) }
        };
        cmd.ExecuteNonQuery();
    }

    public void InsertCotizacion(Cotizacion c)
    {
        if (!Enabled) return;
        using var conn = Open();
        InsertCotizacion(conn, c);
    }

    private static void InsertCotizacion(NpgsqlConnection conn, Cotizacion c)
    {
        var itemsJson = JsonSerializer.Serialize(c.Items);
        using var cmd = new NpgsqlCommand(
            """
            INSERT INTO cotizaciones (id, cliente, fecha, estado, anticipo, descuento, tiempo_entrega_dias, nota, items)
            VALUES (@id, @cli, @f, @est, @ant, @desc, @ted, @nota, @items::jsonb)
            """,
            conn)
        {
            Parameters =
            {
                new("id", c.Id),
                new("cli", c.Cliente),
                new("f", c.Fecha.Date),
                new("est", c.Estado),
                new("ant", c.Anticipo),
                new("desc", c.Descuento),
                new("ted", (object?)c.TiempoEntregaDias ?? DBNull.Value),
                new("nota", c.Nota ?? ""),
                new("items", itemsJson)
            }
        };
        cmd.ExecuteNonQuery();
    }

    public void UpdateCotizacion(Cotizacion c)
    {
        if (!Enabled) return;
        using var conn = Open();
        using var cmd = new NpgsqlCommand(
            """
            UPDATE cotizaciones
            SET estado = @est, anticipo = @ant, descuento = @desc,
                tiempo_entrega_dias = @ted, nota = @nota, items = @items::jsonb
            WHERE id = @id
            """,
            conn)
        {
            Parameters =
            {
                new("id", c.Id),
                new("est", c.Estado),
                new("ant", c.Anticipo),
                new("desc", c.Descuento),
                new("ted", (object?)c.TiempoEntregaDias ?? DBNull.Value),
                new("nota", c.Nota ?? ""),
                new("items", JsonSerializer.Serialize(c.Items))
            }
        };
        cmd.ExecuteNonQuery();
    }
}