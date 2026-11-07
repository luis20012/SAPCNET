using System.Collections.Generic;
using JuninComercial.Desktop.Models;
using MySqlConnector;

namespace JuninComercial.Desktop.Data;

public class ProfileRepository
{
    public List<Profile> ListarTodos()
    {
        var lista = new List<Profile>();
        const string sql = "SELECT id_profile, name, description, status FROM profile ORDER BY name";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            var ordDesc = reader.GetOrdinal("description");
            var ordStatus = reader.GetOrdinal("status");

            while (reader.Read())
            {
                lista.Add(new Profile
                {
                    IdProfile = reader.GetInt32("id_profile"),
                    Name = reader.GetString("name"),
                    Description = reader.IsDBNull(ordDesc) ? null : reader.GetString(ordDesc),
                    Status = reader.IsDBNull(ordStatus) || reader.GetBoolean(ordStatus),
                });
            }
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al listar perfiles: {e.Message}"); }

        return lista;
    }

    public bool Insertar(Profile p)
    {
        const string sql = "INSERT INTO profile (name, description, status, date_create) VALUES (@name, @desc, @status, NOW())";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            AddParams(cmd, p);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al insertar perfil: {e.Message}"); return false; }
    }

    public bool Actualizar(Profile p)
    {
        const string sql = "UPDATE profile SET name = @name, description = @desc, status = @status, date_update = NOW() WHERE id_profile = @id";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            AddParams(cmd, p);
            cmd.Parameters.AddWithValue("@id", p.IdProfile);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al actualizar perfil: {e.Message}"); return false; }
    }

    public bool Eliminar(int id)
    {
        try
        {
            using var conn = DatabaseConnectionFactory.Create();

            // Limpiar user_profile primero
            using (var cmdUp = new MySqlCommand("DELETE FROM user_profile WHERE id_profile = @id", conn))
            {
                cmdUp.Parameters.AddWithValue("@id", id);
                cmdUp.ExecuteNonQuery();
            }

            using var cmd = new MySqlCommand("DELETE FROM profile WHERE id_profile = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al eliminar perfil: {e.Message}"); return false; }
    }

    public bool? ExisteNombre(string nombre, int? excludeId)
    {
        const string sql = """
            SELECT COUNT(*) FROM profile
            WHERE UPPER(name) = UPPER(@name)
              AND (@excludeId IS NULL OR id_profile <> @excludeId)
            """;
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", nombre);
            cmd.Parameters.AddWithValue("@excludeId", (object?)excludeId ?? DBNull.Value);
            return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al validar nombre de perfil: {e.Message}"); return null; }
    }

    public long? ContarUsuarios(int idProfile)
    {
        const string sql = "SELECT COUNT(*) FROM user_profile WHERE id_profile = @id";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idProfile);
            return Convert.ToInt64(cmd.ExecuteScalar());
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al contar usuarios del perfil: {e.Message}"); return null; }
    }

    private static void AddParams(MySqlCommand cmd, Profile p)
    {
        cmd.Parameters.AddWithValue("@name", p.Name);
        cmd.Parameters.AddWithValue("@desc", (object?)p.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@status", p.Status);
    }
}
