using System.Collections.Generic;
using JuninComercial.Desktop.Models;
using MySqlConnector;

namespace JuninComercial.Desktop.Data;

public class ZoneRepository
{
    public List<Zone> ListarTodas()
    {
        var lista = new List<Zone>();
        const string sql = "SELECT id_zone, name FROM zone ORDER BY name";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Zone
                {
                    IdZone = reader.GetInt32("id_zone"),
                    Name = reader.IsDBNull(reader.GetOrdinal("name")) ? string.Empty : reader.GetString("name"),
                });
            }
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al listar zonas: {e.Message}");
        }

        return lista;
    }

    public bool Insertar(Zone z)
    {
        const string sql = "INSERT INTO zone (name, date_create) VALUES (@name, NOW())";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", z.Name);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al insertar zona: {e.Message}");
            return false;
        }
    }

    public bool Actualizar(Zone z)
    {
        const string sql = "UPDATE zone SET name = @name, date_update = NOW() WHERE id_zone = @id";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", z.Name);
            cmd.Parameters.AddWithValue("@id", z.IdZone);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al actualizar zona: {e.Message}");
            return false;
        }
    }

    public bool Eliminar(int idZone)
    {
        const string sql = "DELETE FROM zone WHERE id_zone = @id";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idZone);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al eliminar zona: {e.Message}");
            return false;
        }
    }

    public bool? ExisteNombre(string nombre, int? excludeId)
    {
        const string sql = """
            SELECT COUNT(*) FROM zone
            WHERE UPPER(name) = UPPER(@name)
              AND (@excludeId IS NULL OR id_zone <> @excludeId)
            """;

        return Contar(sql, "validar nombre de zona",
            ("@name", nombre), ("@excludeId", excludeId)) is long n ? n > 0 : null;
    }

    /// <summary>¿Hay entidades que usan esta zona?</summary>
    public long? ContarEntidades(int idZone)
    {
        const string sql = "SELECT COUNT(*) FROM entity WHERE id_zone = @id";
        return Contar(sql, "contar entidades de la zona", ("@id", idZone));
    }

    private static long? Contar(string sql, string operacion, params (string Name, object? Value)[] parameters)
    {
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            foreach (var (name, value) in parameters)
                cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
            return Convert.ToInt64(cmd.ExecuteScalar());
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al {operacion}: {e.Message}");
            return null;
        }
    }
}
