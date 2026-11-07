using System.Collections.Generic;
using JuninComercial.Desktop.Models;
using MySqlConnector;

namespace JuninComercial.Desktop.Data;

public class LoginRepository
{
    public List<Login> ListarTodos()
    {
        var lista = new List<Login>();
        const string sql = "SELECT id_login, name, password, user_type, latitude, longitude FROM login ORDER BY name";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Login
                {
                    IdLogin = reader.GetInt32("id_login"),
                    Name = reader.GetString("name"),
                    Password = reader.GetString("password"),
                    UserType = reader.GetString("user_type"),
                    Latitude = reader.GetDouble("latitude"),
                    Longitude = reader.GetDouble("longitude"),
                });
            }
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al listar logins: {e.Message}"); }

        return lista;
    }

    public bool Insertar(Login l)
    {
        const string sql = "INSERT INTO login (name, password, user_type, latitude, longitude, id_user_create, id_user_update, date_create, date_update) VALUES (@name, @pass, @type, @lat, @lng, 0, 0, NOW(), NOW())";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            AddParams(cmd, l);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al insertar login: {e.Message}"); return false; }
    }

    public bool Actualizar(Login l)
    {
        const string sql = "UPDATE login SET name = @name, password = @pass, user_type = @type, latitude = @lat, longitude = @lng, date_update = NOW() WHERE id_login = @id";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            AddParams(cmd, l);
            cmd.Parameters.AddWithValue("@id", l.IdLogin);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al actualizar login: {e.Message}"); return false; }
    }

    public bool Eliminar(int id)
    {
        const string sql = "DELETE FROM login WHERE id_login = @id";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al eliminar login: {e.Message}"); return false; }
    }

    public bool? ExisteNombre(string nombre, int? excludeId)
    {
        const string sql = """
            SELECT COUNT(*) FROM login
            WHERE UPPER(name) = UPPER(@name)
              AND (@excludeId IS NULL OR id_login <> @excludeId)
            """;
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", nombre);
            cmd.Parameters.AddWithValue("@excludeId", (object?)excludeId ?? DBNull.Value);
            return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al validar nombre de login: {e.Message}"); return null; }
    }

    private static void AddParams(MySqlCommand cmd, Login l)
    {
        cmd.Parameters.AddWithValue("@name", l.Name);
        cmd.Parameters.AddWithValue("@pass", l.Password);
        cmd.Parameters.AddWithValue("@type", l.UserType);
        cmd.Parameters.AddWithValue("@lat", l.Latitude);
        cmd.Parameters.AddWithValue("@lng", l.Longitude);
    }
}
