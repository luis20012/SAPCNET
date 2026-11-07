using System.Collections.Generic;
using JuninComercial.Desktop.Models;
using MySqlConnector;

namespace JuninComercial.Desktop.Data;

public class EstablishmentRepository
{
    public List<Establishment> ListarTodos()
    {
        var lista = new List<Establishment>();
        const string sql = """
            SELECT e.id_establishment, e.name, e.id_departament, e.id_address, e.id_zone,
                   d.name AS dept_name, z.name AS zone_name, a.street
            FROM establishment e
            LEFT JOIN departament d ON d.id_departament = e.id_departament
            LEFT JOIN zone z ON z.id_zone = e.id_zone
            LEFT JOIN address a ON a.id_address = e.id_address
            ORDER BY e.name
            """;

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            var ordDept = reader.GetOrdinal("dept_name");
            var ordZone = reader.GetOrdinal("zone_name");
            var ordStreet = reader.GetOrdinal("street");

            while (reader.Read())
            {
                lista.Add(new Establishment
                {
                    IdEstablishment = reader.GetInt32("id_establishment"),
                    Name = reader.GetString("name"),
                    IdDepartment = reader.GetInt32("id_departament"),
                    IdAddress = reader.GetInt32("id_address"),
                    IdZone = reader.GetInt32("id_zone"),
                    DepartmentName = reader.IsDBNull(ordDept) ? string.Empty : reader.GetString(ordDept),
                    ZoneName = reader.IsDBNull(ordZone) ? string.Empty : reader.GetString(ordZone),
                    Street = reader.IsDBNull(ordStreet) ? string.Empty : reader.GetString(ordStreet),
                });
            }
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al listar establecimientos: {e.Message}"); }

        return lista;
    }

    /// <summary>Crea un address + establishment en secuencia.</summary>
    public bool Insertar(Establishment est, string street)
    {
        try
        {
            using var conn = DatabaseConnectionFactory.Create();

            // 1) Insertar address
            using (var cmdAddr = new MySqlCommand("INSERT INTO address (street, date_create) VALUES (@street, NOW()); SELECT LAST_INSERT_ID();", conn))
            {
                cmdAddr.Parameters.AddWithValue("@street", street);
                est.IdAddress = Convert.ToInt32(cmdAddr.ExecuteScalar());
            }

            // 2) Insertar establishment
            const string sql = "INSERT INTO establishment (name, id_departament, id_address, id_zone, date_create) VALUES (@name, @dept, @addr, @zone, NOW())";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", est.Name);
            cmd.Parameters.AddWithValue("@dept", est.IdDepartment);
            cmd.Parameters.AddWithValue("@addr", est.IdAddress);
            cmd.Parameters.AddWithValue("@zone", est.IdZone);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al insertar establecimiento: {e.Message}"); return false; }
    }

    public bool Actualizar(Establishment est, string street)
    {
        try
        {
            using var conn = DatabaseConnectionFactory.Create();

            // Actualizar address
            using (var cmdAddr = new MySqlCommand("UPDATE address SET street = @street, date_update = NOW() WHERE id_address = @id", conn))
            {
                cmdAddr.Parameters.AddWithValue("@street", street);
                cmdAddr.Parameters.AddWithValue("@id", est.IdAddress);
                cmdAddr.ExecuteNonQuery();
            }

            const string sql = "UPDATE establishment SET name = @name, id_departament = @dept, id_zone = @zone, date_update = NOW() WHERE id_establishment = @id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", est.Name);
            cmd.Parameters.AddWithValue("@dept", est.IdDepartment);
            cmd.Parameters.AddWithValue("@zone", est.IdZone);
            cmd.Parameters.AddWithValue("@id", est.IdEstablishment);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al actualizar establecimiento: {e.Message}"); return false; }
    }

    public bool Eliminar(int idEstablishment, int idAddress)
    {
        try
        {
            using var conn = DatabaseConnectionFactory.Create();

            using (var cmd = new MySqlCommand("DELETE FROM establishment WHERE id_establishment = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", idEstablishment);
                cmd.ExecuteNonQuery();
            }

            // Best-effort address cleanup
            try
            {
                using var cmdAddr = new MySqlCommand("DELETE FROM address WHERE id_address = @id", conn);
                cmdAddr.Parameters.AddWithValue("@id", idAddress);
                cmdAddr.ExecuteNonQuery();
            }
            catch { /* address puede estar en uso por otra entidad */ }

            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al eliminar establecimiento: {e.Message}"); return false; }
    }

    public bool? ExisteNombre(string nombre, int? excludeId)
    {
        const string sql = """
            SELECT COUNT(*) FROM establishment
            WHERE UPPER(name) = UPPER(@name)
              AND (@excludeId IS NULL OR id_establishment <> @excludeId)
            """;
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", nombre);
            cmd.Parameters.AddWithValue("@excludeId", (object?)excludeId ?? DBNull.Value);
            return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al validar nombre: {e.Message}"); return null; }
    }

    public List<Department> ListarDepartamentos()
    {
        var lista = new List<Department>();
        const string sql = "SELECT id_departament, name FROM departament ORDER BY name";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                lista.Add(new Department { IdDepartment = reader.GetInt32("id_departament"), Name = reader.GetString("name") });
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al listar departamentos: {e.Message}"); }
        return lista;
    }

    public List<Zone> ListarZonas()
    {
        var lista = new List<Zone>();
        const string sql = "SELECT id_zone, name FROM zone ORDER BY name";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                lista.Add(new Zone { IdZone = reader.GetInt32("id_zone"), Name = reader.GetString("name") });
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al listar zonas: {e.Message}"); }
        return lista;
    }
}
