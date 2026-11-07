using System.Collections.Generic;
using JuninComercial.Desktop.Models;
using MySqlConnector;

namespace JuninComercial.Desktop.Data;

public class StateRepository
{
    public List<State> ListarTodos()
    {
        var lista = new List<State>();
        const string sql = "SELECT id_state, name FROM state ORDER BY name";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new State
                {
                    IdState = reader.GetInt32("id_state"),
                    Name = reader.GetString("name"),
                });
            }
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al listar estados: {e.Message}");
        }

        return lista;
    }

    public bool Insertar(State s)
    {
        const string sql = "INSERT INTO state (name, date_create) VALUES (@name, NOW())";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", s.Name);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al insertar estado: {e.Message}");
            return false;
        }
    }

    public bool Actualizar(State s)
    {
        const string sql = "UPDATE state SET name = @name, date_update = NOW() WHERE id_state = @id";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", s.Name);
            cmd.Parameters.AddWithValue("@id", s.IdState);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al actualizar estado: {e.Message}");
            return false;
        }
    }

    public bool Eliminar(int idState)
    {
        const string sql = "DELETE FROM state WHERE id_state = @id";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idState);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al eliminar estado: {e.Message}");
            return false;
        }
    }

    public bool? ExisteNombre(string nombre, int? excludeId)
    {
        const string sql = """
            SELECT COUNT(*) FROM state
            WHERE UPPER(name) = UPPER(@name)
              AND (@excludeId IS NULL OR id_state <> @excludeId)
            """;

        return Contar(sql, "validar nombre de estado",
            ("@name", nombre), ("@excludeId", excludeId)) is long n ? n > 0 : null;
    }

    public long? ContarEntidades(int idState)
    {
        const string sql = "SELECT COUNT(*) FROM entity WHERE id_state = @id";
        return Contar(sql, "contar entidades con el estado", ("@id", idState));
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
