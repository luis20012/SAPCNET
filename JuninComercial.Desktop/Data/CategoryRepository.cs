using System.Collections.Generic;
using JuninComercial.Desktop.Models;
using MySqlConnector;

namespace JuninComercial.Desktop.Data;

public class CategoryRepository
{
    public List<Category> ListarTodas()
    {
        var lista = new List<Category>();
        const string sql = "SELECT id_category, name, type FROM category ORDER BY name";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Category
                {
                    IdCategory = reader.GetInt32("id_category"),
                    Name = reader.GetString("name"),
                    Type = reader.GetString("type"),
                });
            }
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al listar categorías: {e.Message}");
        }

        return lista;
    }

    public bool Insertar(Category c)
    {
        const string sql = "INSERT INTO category (name, type, date_create) VALUES (@name, @type, NOW())";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", c.Name);
            cmd.Parameters.AddWithValue("@type", c.Type);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al insertar categoría: {e.Message}");
            return false;
        }
    }

    public bool Actualizar(Category c)
    {
        const string sql = "UPDATE category SET name = @name, type = @type, date_update = NOW() WHERE id_category = @id";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", c.Name);
            cmd.Parameters.AddWithValue("@type", c.Type);
            cmd.Parameters.AddWithValue("@id", c.IdCategory);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al actualizar categoría: {e.Message}");
            return false;
        }
    }

    public bool Eliminar(int idCategory)
    {
        const string sql = "DELETE FROM category WHERE id_category = @id";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idCategory);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al eliminar categoría: {e.Message}");
            return false;
        }
    }

    public bool? ExisteNombre(string nombre, int? excludeId)
    {
        const string sql = """
            SELECT COUNT(*) FROM category
            WHERE UPPER(name) = UPPER(@name)
              AND (@excludeId IS NULL OR id_category <> @excludeId)
            """;

        return Contar(sql, "validar nombre de categoría",
            ("@name", nombre), ("@excludeId", excludeId)) is long n ? n > 0 : null;
    }

    /// <summary>¿Hay entidades asociadas a esta categoría vía entity_category?</summary>
    public long? ContarEntidades(int idCategory)
    {
        const string sql = "SELECT COUNT(*) FROM entity_category WHERE id_category = @id";
        return Contar(sql, "contar entidades con la categoría", ("@id", idCategory));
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
