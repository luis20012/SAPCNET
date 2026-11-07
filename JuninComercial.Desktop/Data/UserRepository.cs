using System.Collections.Generic;
using JuninComercial.Desktop.Models;
using MySqlConnector;

namespace JuninComercial.Desktop.Data;

public class UserRepository
{
    public List<User> ListarTodos()
    {
        var lista = new List<User>();
        const string sql = """
            SELECT u.id_user, u.first_name, u.last_name, u.email, u.phone, u.id_state,
                   s.name AS state_name
            FROM user u
            LEFT JOIN state s ON s.id_state = u.id_state
            ORDER BY u.last_name, u.first_name
            """;

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            var ordLast = reader.GetOrdinal("last_name");
            var ordPhone = reader.GetOrdinal("phone");
            var ordState = reader.GetOrdinal("id_state");
            var ordStateName = reader.GetOrdinal("state_name");

            while (reader.Read())
            {
                lista.Add(new User
                {
                    IdUser = reader.GetInt32("id_user"),
                    FirstName = reader.GetString("first_name"),
                    LastName = reader.IsDBNull(ordLast) ? null : reader.GetString(ordLast),
                    Email = reader.GetString("email"),
                    Phone = reader.IsDBNull(ordPhone) ? null : reader.GetString(ordPhone),
                    IdState = reader.IsDBNull(ordState) ? null : reader.GetInt32(ordState),
                    StateName = reader.IsDBNull(ordStateName) ? string.Empty : reader.GetString(ordStateName),
                });
            }
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al listar usuarios: {e.Message}"); }

        return lista;
    }

    public bool Insertar(User u)
    {
        const string sql = "INSERT INTO user (first_name, last_name, email, phone, id_state, date_create) VALUES (@fn, @ln, @email, @phone, @state, NOW())";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            AddParams(cmd, u);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al insertar usuario: {e.Message}"); return false; }
    }

    public bool Actualizar(User u)
    {
        const string sql = "UPDATE user SET first_name = @fn, last_name = @ln, email = @email, phone = @phone, id_state = @state, date_update = NOW() WHERE id_user = @id";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            AddParams(cmd, u);
            cmd.Parameters.AddWithValue("@id", u.IdUser);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al actualizar usuario: {e.Message}"); return false; }
    }

    public bool Eliminar(int id)
    {
        try
        {
            using var conn = DatabaseConnectionFactory.Create();

            // Limpiar user_profile primero
            using (var cmdUp = new MySqlCommand("DELETE FROM user_profile WHERE id_user = @id", conn))
            {
                cmdUp.Parameters.AddWithValue("@id", id);
                cmdUp.ExecuteNonQuery();
            }

            using var cmd = new MySqlCommand("DELETE FROM user WHERE id_user = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al eliminar usuario: {e.Message}"); return false; }
    }

    public bool? ExisteEmail(string email, int? excludeId)
    {
        const string sql = """
            SELECT COUNT(*) FROM user
            WHERE UPPER(email) = UPPER(@email)
              AND (@excludeId IS NULL OR id_user <> @excludeId)
            """;
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@excludeId", (object?)excludeId ?? DBNull.Value);
            return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al validar email: {e.Message}"); return null; }
    }

    public long? ContarPerfiles(int idUser)
    {
        const string sql = "SELECT COUNT(*) FROM user_profile WHERE id_user = @id";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idUser);
            return Convert.ToInt64(cmd.ExecuteScalar());
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al contar perfiles: {e.Message}"); return null; }
    }

    private static void AddParams(MySqlCommand cmd, User u)
    {
        cmd.Parameters.AddWithValue("@fn", u.FirstName);
        cmd.Parameters.AddWithValue("@ln", (object?)u.LastName ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@email", u.Email);
        cmd.Parameters.AddWithValue("@phone", (object?)u.Phone ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@state", (object?)u.IdState ?? DBNull.Value);
    }
}
