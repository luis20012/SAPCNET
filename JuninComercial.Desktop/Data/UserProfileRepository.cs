using System.Collections.Generic;
using JuninComercial.Desktop.Models;
using MySqlConnector;

namespace JuninComercial.Desktop.Data;

public class UserProfileRepository
{
    public List<UserProfile> ListarTodos()
    {
        var lista = new List<UserProfile>();
        const string sql = """
            SELECT up.id_user, up.id_profile,
                   CONCAT(u.first_name, COALESCE(CONCAT(' ', u.last_name), '')) AS user_name,
                   p.name AS profile_name
            FROM user_profile up
            LEFT JOIN user u ON u.id_user = up.id_user
            LEFT JOIN profile p ON p.id_profile = up.id_profile
            ORDER BY user_name, profile_name
            """;

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            var ordUserName = reader.GetOrdinal("user_name");
            var ordProfileName = reader.GetOrdinal("profile_name");

            while (reader.Read())
            {
                lista.Add(new UserProfile
                {
                    IdUser = reader.GetInt32("id_user"),
                    IdProfile = reader.GetInt32("id_profile"),
                    UserName = reader.IsDBNull(ordUserName) ? string.Empty : reader.GetString(ordUserName),
                    ProfileName = reader.IsDBNull(ordProfileName) ? string.Empty : reader.GetString(ordProfileName),
                });
            }
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al listar asignaciones: {e.Message}"); }

        return lista;
    }

    public bool Insertar(int idUser, int idProfile)
    {
        const string sql = "INSERT INTO user_profile (id_user, id_profile, date_create) VALUES (@user, @profile, NOW())";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@user", idUser);
            cmd.Parameters.AddWithValue("@profile", idProfile);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al asignar perfil: {e.Message}"); return false; }
    }

    public bool Eliminar(int idUser, int idProfile)
    {
        const string sql = "DELETE FROM user_profile WHERE id_user = @user AND id_profile = @profile";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@user", idUser);
            cmd.Parameters.AddWithValue("@profile", idProfile);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al eliminar asignación: {e.Message}"); return false; }
    }

    public bool? Existe(int idUser, int idProfile)
    {
        const string sql = "SELECT COUNT(*) FROM user_profile WHERE id_user = @user AND id_profile = @profile";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@user", idUser);
            cmd.Parameters.AddWithValue("@profile", idProfile);
            return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al verificar asignación: {e.Message}"); return null; }
    }

    public List<User> ListarUsuarios()
    {
        var lista = new List<User>();
        const string sql = "SELECT id_user, first_name, last_name FROM user ORDER BY last_name, first_name";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            var ordLast = reader.GetOrdinal("last_name");
            while (reader.Read())
            {
                lista.Add(new User
                {
                    IdUser = reader.GetInt32("id_user"),
                    FirstName = reader.GetString("first_name"),
                    LastName = reader.IsDBNull(ordLast) ? null : reader.GetString(ordLast),
                });
            }
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al listar usuarios: {e.Message}"); }
        return lista;
    }

    public List<Profile> ListarPerfiles()
    {
        var lista = new List<Profile>();
        const string sql = "SELECT id_profile, name FROM profile WHERE status = 1 ORDER BY name";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                lista.Add(new Profile { IdProfile = reader.GetInt32("id_profile"), Name = reader.GetString("name") });
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al listar perfiles: {e.Message}"); }
        return lista;
    }
}
