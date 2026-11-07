using System.Collections.Generic;
using JuninComercial.Desktop.Models;
using MySqlConnector;

namespace JuninComercial.Desktop.Data;

public class DimensionRepository
{
    public List<Dimension> ListarTodas()
    {
        var lista = new List<Dimension>();
        const string sql = "SELECT id_dimension, name FROM dimension ORDER BY name";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Dimension
                {
                    IdDimension = reader.GetInt32("id_dimension"),
                    Name = reader.GetString("name"),
                });
            }
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al listar dimensiones: {e.Message}");
        }

        return lista;
    }

    public bool Insertar(Dimension d)
    {
        const string sql = "INSERT INTO dimension (name, id_user_create, date_create) VALUES (@name, 0, NOW())";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", d.Name);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al insertar dimensión: {e.Message}");
            return false;
        }
    }

    public bool Actualizar(Dimension d)
    {
        const string sql = "UPDATE dimension SET name = @name, date_update = NOW() WHERE id_dimension = @id";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", d.Name);
            cmd.Parameters.AddWithValue("@id", d.IdDimension);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al actualizar dimensión: {e.Message}");
            return false;
        }
    }

    public bool Eliminar(int idDimension)
    {
        const string sql = "DELETE FROM dimension WHERE id_dimension = @id";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idDimension);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al eliminar dimensión: {e.Message}");
            return false;
        }
    }

    public bool? ExisteNombre(string nombre, int? excludeId)
    {
        const string sql = """
            SELECT COUNT(*) FROM dimension
            WHERE UPPER(name) = UPPER(@name)
              AND (@excludeId IS NULL OR id_dimension <> @excludeId)
            """;

        return Contar(sql, "validar nombre de dimensión",
            ("@name", nombre), ("@excludeId", excludeId)) is long n ? n > 0 : null;
    }

    public long? ContarEntidades(int idDimension)
    {
        const string sql = "SELECT COUNT(*) FROM entity WHERE id_dimension = @id";
        return Contar(sql, "contar entidades con la dimensión", ("@id", idDimension));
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
