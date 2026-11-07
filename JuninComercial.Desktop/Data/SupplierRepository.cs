using System.Collections.Generic;
using JuninComercial.Desktop.Models;
using MySqlConnector;

namespace JuninComercial.Desktop.Data;

public class SupplierRepository
{
    public List<Supplier> ListarTodos()
    {
        var lista = new List<Supplier>();
        const string sql = "SELECT id_supplier, name, cuit, phone FROM supplier ORDER BY name";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            var ordPhone = reader.GetOrdinal("phone");

            while (reader.Read())
            {
                lista.Add(new Supplier
                {
                    IdSupplier = reader.GetInt32("id_supplier"),
                    Name = reader.GetString("name"),
                    Cuit = reader.GetString("cuit"),
                    Phone = reader.IsDBNull(ordPhone) ? null : reader.GetString(ordPhone),
                });
            }
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al listar proveedores: {e.Message}");
        }

        return lista;
    }

    public bool Insertar(Supplier s)
    {
        const string sql = "INSERT INTO supplier (name, cuit, phone, date_create) VALUES (@name, @cuit, @phone, NOW())";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", s.Name);
            cmd.Parameters.AddWithValue("@cuit", s.Cuit);
            cmd.Parameters.AddWithValue("@phone", (object?)s.Phone ?? DBNull.Value);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al insertar proveedor: {e.Message}"); return false; }
    }

    public bool Actualizar(Supplier s)
    {
        const string sql = "UPDATE supplier SET name = @name, cuit = @cuit, phone = @phone, date_update = NOW() WHERE id_supplier = @id";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", s.Name);
            cmd.Parameters.AddWithValue("@cuit", s.Cuit);
            cmd.Parameters.AddWithValue("@phone", (object?)s.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@id", s.IdSupplier);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al actualizar proveedor: {e.Message}"); return false; }
    }

    public bool Eliminar(int idSupplier)
    {
        const string sql = "DELETE FROM supplier WHERE id_supplier = @id";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idSupplier);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al eliminar proveedor: {e.Message}"); return false; }
    }

    public bool? ExisteNombre(string nombre, int? excludeId)
    {
        const string sql = """
            SELECT COUNT(*) FROM supplier
            WHERE UPPER(name) = UPPER(@name)
              AND (@excludeId IS NULL OR id_supplier <> @excludeId)
            """;
        return Contar(sql, "validar nombre de proveedor", ("@name", nombre), ("@excludeId", excludeId)) is long n ? n > 0 : null;
    }

    public bool? ExisteCuit(string cuit, int? excludeId)
    {
        const string sql = """
            SELECT COUNT(*) FROM supplier
            WHERE cuit = @cuit
              AND (@excludeId IS NULL OR id_supplier <> @excludeId)
            """;
        return Contar(sql, "validar CUIT de proveedor", ("@cuit", cuit), ("@excludeId", excludeId)) is long n ? n > 0 : null;
    }

    private static long? Contar(string sql, string operacion, params (string Name, object? Value)[] parameters)
    {
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            foreach (var (name, value) in parameters) cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
            return Convert.ToInt64(cmd.ExecuteScalar());
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al {operacion}: {e.Message}"); return null; }
    }
}
