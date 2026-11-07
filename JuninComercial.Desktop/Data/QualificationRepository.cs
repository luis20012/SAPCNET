using System.Collections.Generic;
using JuninComercial.Desktop.Models;
using MySqlConnector;

namespace JuninComercial.Desktop.Data;

public class QualificationRepository
{
    public List<Qualification> ListarTodas()
    {
        var lista = new List<Qualification>();
        const string sql = "SELECT id_qualification, name FROM qualification ORDER BY name";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Qualification
                {
                    IdQualification = reader.GetInt32("id_qualification"),
                    Name = reader.GetString("name"),
                });
            }
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al listar calificaciones: {e.Message}"); }

        return lista;
    }

    public bool Insertar(Qualification q)
    {
        const string sql = "INSERT INTO qualification (name, date_create) VALUES (@name, NOW())";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", q.Name);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al insertar calificación: {e.Message}"); return false; }
    }

    public bool Actualizar(Qualification q)
    {
        const string sql = "UPDATE qualification SET name = @name, date_update = NOW() WHERE id_qualification = @id";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", q.Name);
            cmd.Parameters.AddWithValue("@id", q.IdQualification);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al actualizar calificación: {e.Message}"); return false; }
    }

    public bool Eliminar(int id)
    {
        const string sql = "DELETE FROM qualification WHERE id_qualification = @id";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al eliminar calificación: {e.Message}"); return false; }
    }

    public bool? ExisteNombre(string nombre, int? excludeId)
    {
        const string sql = """
            SELECT COUNT(*) FROM qualification
            WHERE UPPER(name) = UPPER(@name)
              AND (@excludeId IS NULL OR id_qualification <> @excludeId)
            """;
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", nombre);
            cmd.Parameters.AddWithValue("@excludeId", (object?)excludeId ?? DBNull.Value);
            return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al validar nombre de calificación: {e.Message}"); return null; }
    }
}
