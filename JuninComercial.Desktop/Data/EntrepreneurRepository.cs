using System.Collections.Generic;
using JuninComercial.Desktop.Models;
using MySqlConnector;

namespace JuninComercial.Desktop.Data;

public class EntrepreneurRepository
{
    public List<Entrepreneur> ListarTodos()
    {
        var lista = new List<Entrepreneur>();
        const string sql = """
            SELECT e.id_entrepreneur, e.name, e.surname, e.phone, e.email,
                   e.estimated_investment, e.id_category, e.id_user,
                   c.name AS cat_name
            FROM entrepreneur e
            LEFT JOIN category c ON c.id_category = e.id_category
            ORDER BY e.surname, e.name
            """;

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            var ordPhone = reader.GetOrdinal("phone");
            var ordEmail = reader.GetOrdinal("email");
            var ordInv = reader.GetOrdinal("estimated_investment");
            var ordCat = reader.GetOrdinal("id_category");
            var ordCatName = reader.GetOrdinal("cat_name");

            while (reader.Read())
            {
                lista.Add(new Entrepreneur
                {
                    IdEntrepreneur = reader.GetInt32("id_entrepreneur"),
                    Name = reader.GetString("name"),
                    Surname = reader.GetString("surname"),
                    Phone = reader.IsDBNull(ordPhone) ? null : reader.GetString(ordPhone),
                    Email = reader.IsDBNull(ordEmail) ? null : reader.GetString(ordEmail),
                    EstimatedInvestment = reader.IsDBNull(ordInv) ? null : reader.GetDecimal(ordInv),
                    IdCategory = reader.IsDBNull(ordCat) ? null : reader.GetInt32(ordCat),
                    CategoryName = reader.IsDBNull(ordCatName) ? string.Empty : reader.GetString(ordCatName),
                });
            }
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al listar emprendedores: {e.Message}"); }

        return lista;
    }

    public bool Insertar(Entrepreneur ent)
    {
        const string sql = """
            INSERT INTO entrepreneur (name, surname, phone, email, estimated_investment, id_category, id_user_create, date_create)
            VALUES (@name, @surname, @phone, @email, @inv, @cat, 0, NOW())
            """;
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            AddParams(cmd, ent);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al insertar emprendedor: {e.Message}"); return false; }
    }

    public bool Actualizar(Entrepreneur ent)
    {
        const string sql = """
            UPDATE entrepreneur SET name = @name, surname = @surname, phone = @phone,
            email = @email, estimated_investment = @inv, id_category = @cat, date_update = NOW()
            WHERE id_entrepreneur = @id
            """;
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            AddParams(cmd, ent);
            cmd.Parameters.AddWithValue("@id", ent.IdEntrepreneur);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al actualizar emprendedor: {e.Message}"); return false; }
    }

    public bool Eliminar(int id)
    {
        const string sql = "DELETE FROM entrepreneur WHERE id_entrepreneur = @id";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al eliminar emprendedor: {e.Message}"); return false; }
    }

    public bool? ExisteNombreApellido(string nombre, string surname, int? excludeId)
    {
        const string sql = """
            SELECT COUNT(*) FROM entrepreneur
            WHERE UPPER(name) = UPPER(@name) AND UPPER(surname) = UPPER(@surname)
              AND (@excludeId IS NULL OR id_entrepreneur <> @excludeId)
            """;
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", nombre);
            cmd.Parameters.AddWithValue("@surname", surname);
            cmd.Parameters.AddWithValue("@excludeId", (object?)excludeId ?? DBNull.Value);
            return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al validar emprendedor: {e.Message}"); return null; }
    }

    public List<Category> ListarCategorias()
    {
        var lista = new List<Category>();
        const string sql = "SELECT id_category, name FROM category ORDER BY name";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                lista.Add(new Category { IdCategory = reader.GetInt32("id_category"), Name = reader.GetString("name") });
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al listar categorías: {e.Message}"); }
        return lista;
    }

    private static void AddParams(MySqlCommand cmd, Entrepreneur ent)
    {
        cmd.Parameters.AddWithValue("@name", ent.Name);
        cmd.Parameters.AddWithValue("@surname", ent.Surname);
        cmd.Parameters.AddWithValue("@phone", (object?)ent.Phone ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@email", (object?)ent.Email ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@inv", (object?)ent.EstimatedInvestment ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@cat", (object?)ent.IdCategory ?? DBNull.Value);
    }
}
