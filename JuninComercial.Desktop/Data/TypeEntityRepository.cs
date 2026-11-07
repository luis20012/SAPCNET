using System.Collections.Generic;
using JuninComercial.Desktop.Models;
using MySqlConnector;

namespace JuninComercial.Desktop.Data;

public class TypeEntityRepository
{
    public List<TypeEntity> ListarTodos()
    {
        var lista = new List<TypeEntity>();
        const string sql = "SELECT id_type_entity, name FROM type_entity ORDER BY name";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new TypeEntity
                {
                    IdTypeEntity = reader.GetInt32("id_type_entity"),
                    Name = reader.GetString("name"),
                });
            }
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al listar tipos de entidad: {e.Message}"); }

        return lista;
    }

    public bool Insertar(TypeEntity t)
    {
        const string sql = "INSERT INTO type_entity (name, date_create) VALUES (@name, NOW())";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", t.Name);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al insertar tipo de entidad: {e.Message}"); return false; }
    }

    public bool Actualizar(TypeEntity t)
    {
        const string sql = "UPDATE type_entity SET name = @name, date_update = NOW() WHERE id_type_entity = @id";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", t.Name);
            cmd.Parameters.AddWithValue("@id", t.IdTypeEntity);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al actualizar tipo de entidad: {e.Message}"); return false; }
    }

    public bool Eliminar(int id)
    {
        const string sql = "DELETE FROM type_entity WHERE id_type_entity = @id";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al eliminar tipo de entidad: {e.Message}"); return false; }
    }

    public bool? ExisteNombre(string nombre, int? excludeId)
    {
        const string sql = """
            SELECT COUNT(*) FROM type_entity
            WHERE UPPER(name) = UPPER(@name)
              AND (@excludeId IS NULL OR id_type_entity <> @excludeId)
            """;
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", nombre);
            cmd.Parameters.AddWithValue("@excludeId", (object?)excludeId ?? DBNull.Value);
            return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al validar nombre de tipo de entidad: {e.Message}"); return null; }
    }
}
