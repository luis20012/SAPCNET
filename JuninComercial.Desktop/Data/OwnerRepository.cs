using System.Collections.Generic;
using JuninComercial.Desktop.Models;
using MySqlConnector;

namespace JuninComercial.Desktop.Data;

/// <summary>
/// CRUD de propietarios. Nota: date_create y date_update son INT en la base (diseño legacy),
/// así que se guardan como Unix timestamp.
/// </summary>
public class OwnerRepository
{
    public List<Owner> ListarTodos()
    {
        var lista = new List<Owner>();
        const string sql = "SELECT id_owner, name, phone, email, cuit, address FROM owner ORDER BY name";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            var ordEmail = reader.GetOrdinal("email");

            while (reader.Read())
            {
                lista.Add(new Owner
                {
                    IdOwner = reader.GetInt32("id_owner"),
                    Name = reader.GetString("name"),
                    Phone = reader.GetString("phone"),
                    Email = reader.IsDBNull(ordEmail) ? null : reader.GetString(ordEmail),
                    Cuit = reader.GetInt32("cuit"),
                    Address = reader.GetString("address"),
                });
            }
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al listar propietarios: {e.Message}"); }

        return lista;
    }

    public bool Insertar(Owner o)
    {
        const string sql = "INSERT INTO owner (name, phone, email, cuit, address, date_create) VALUES (@name, @phone, @email, @cuit, @address, UNIX_TIMESTAMP())";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            AddParams(cmd, o);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al insertar propietario: {e.Message}"); return false; }
    }

    public bool Actualizar(Owner o)
    {
        const string sql = "UPDATE owner SET name = @name, phone = @phone, email = @email, cuit = @cuit, address = @address, date_update = UNIX_TIMESTAMP() WHERE id_owner = @id";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            AddParams(cmd, o);
            cmd.Parameters.AddWithValue("@id", o.IdOwner);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al actualizar propietario: {e.Message}"); return false; }
    }

    public bool Eliminar(int idOwner)
    {
        const string sql = "DELETE FROM owner WHERE id_owner = @id";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idOwner);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al eliminar propietario: {e.Message}"); return false; }
    }

    public bool? ExisteNombre(string nombre, int? excludeId)
    {
        const string sql = """
            SELECT COUNT(*) FROM owner
            WHERE UPPER(name) = UPPER(@name)
              AND (@excludeId IS NULL OR id_owner <> @excludeId)
            """;
        return Contar(sql, "validar nombre de propietario", ("@name", nombre), ("@excludeId", excludeId)) is long n ? n > 0 : null;
    }

    /// <summary>¿Hay adjuntos que apuntan a este propietario?</summary>
    public long? ContarAdjuntos(int idOwner)
    {
        const string sql = "SELECT COUNT(*) FROM owner_attachment WHERE id_owner = @id";
        return Contar(sql, "contar adjuntos del propietario", ("@id", idOwner));
    }

    private static void AddParams(MySqlCommand cmd, Owner o)
    {
        cmd.Parameters.AddWithValue("@name", o.Name);
        cmd.Parameters.AddWithValue("@phone", o.Phone);
        cmd.Parameters.AddWithValue("@email", (object?)o.Email ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@cuit", o.Cuit);
        cmd.Parameters.AddWithValue("@address", o.Address);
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
