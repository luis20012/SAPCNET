using System.Collections.Generic;
using JuninComercial.Desktop.Models;
using MySqlConnector;

namespace JuninComercial.Desktop.Data;

/// <summary>
/// Manejo de direcciones. Las entidades apuntan a address vía id_address,
/// así que al crear una entidad primero se crea (o reutiliza) una dirección.
/// </summary>
public class AddressRepository
{
    /// <summary>Inserta una dirección y devuelve su id_address, o -1 si falla.</summary>
    public int Insertar(string street)
    {
        const string sql = "INSERT INTO address (street, date_create) VALUES (@street, NOW())";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@street", street);
            cmd.ExecuteNonQuery();
            return (int)cmd.LastInsertedId;
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al insertar dirección: {e.Message}");
            return -1;
        }
    }

    public bool Actualizar(int idAddress, string street)
    {
        const string sql = "UPDATE address SET street = @street, date_update = NOW() WHERE id_address = @id";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@street", street);
            cmd.Parameters.AddWithValue("@id", idAddress);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al actualizar dirección: {e.Message}");
            return false;
        }
    }

    public bool Eliminar(int idAddress)
    {
        const string sql = "DELETE FROM address WHERE id_address = @id";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idAddress);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al eliminar dirección: {e.Message}");
            return false;
        }
    }
}
