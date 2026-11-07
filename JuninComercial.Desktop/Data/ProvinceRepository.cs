using System.Collections.Generic;
using JuninComercial.Desktop.Models;
using MySqlConnector;

namespace JuninComercial.Desktop.Data;

/// <summary>
/// CRUD de provincias + consultas de validación.
/// Nota: en la base, id_country es VARCHAR(45) (no INT), así que se guarda/lee como string.
/// También dtae_update tiene un typo (no date_update).
/// </summary>
public class ProvinceRepository
{
    public List<Province> ListarTodas()
    {
        var lista = new List<Province>();
        const string sql = """
            SELECT p.id_province, p.name, p.id_country, c.name AS country_name
            FROM province p
            LEFT JOIN country c ON c.id_country = CAST(p.id_country AS UNSIGNED)
            ORDER BY p.name
            """;

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            var ordCountry = reader.GetOrdinal("id_country");
            var ordCountryName = reader.GetOrdinal("country_name");

            while (reader.Read())
            {
                lista.Add(new Province
                {
                    IdProvince = reader.GetInt32("id_province"),
                    Name = reader.GetString("name"),
                    IdCountry = reader.IsDBNull(ordCountry) ? null : ParseInt(reader.GetString(ordCountry)),
                    CountryName = reader.IsDBNull(ordCountryName) ? null : reader.GetString(ordCountryName),
                });
            }
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al listar provincias: {e.Message}");
        }

        return lista;
    }

    /// <returns>true si se insertó correctamente; false si hubo un error de base de datos.</returns>
    public bool Insertar(Province p)
    {
        const string sql = """
            INSERT INTO province (name, id_country, id_user_create, date_create)
            VALUES (@name, @idCountry, '0', NOW())
            """;

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", p.Name);
            cmd.Parameters.AddWithValue("@idCountry", p.IdCountry?.ToString() ?? (object)DBNull.Value);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al insertar provincia: {e.Message}");
            return false;
        }
    }

    /// <returns>true si se actualizó correctamente; false si hubo un error de base de datos.</returns>
    public bool Actualizar(Province p)
    {
        const string sql = """
            UPDATE province
            SET name = @name, id_country = @idCountry, dtae_update = NOW()
            WHERE id_province = @id
            """;

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", p.Name);
            cmd.Parameters.AddWithValue("@idCountry", p.IdCountry?.ToString() ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@id", p.IdProvince);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al actualizar provincia: {e.Message}");
            return false;
        }
    }

    /// <returns>true si se eliminó correctamente; false si hubo un error de base de datos.</returns>
    public bool Eliminar(int idProvince)
    {
        const string sql = "DELETE FROM province WHERE id_province = @id";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idProvince);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al eliminar provincia: {e.Message}");
            return false;
        }
    }

    /// <summary>¿Hay otra provincia con este nombre en el mismo país (sin distinguir mayúsculas)?</summary>
    /// <returns>null si hubo un error de base de datos.</returns>
    public bool? ExisteNombreEnPais(string nombre, int? idCountry, int? excludeId)
    {
        const string sql = """
            SELECT COUNT(*) FROM province
            WHERE UPPER(name) = UPPER(@name)
              AND id_country <=> @idCountry
              AND (@excludeId IS NULL OR id_province <> @excludeId)
            """;

        return Contar(sql, "validar nombre de provincia",
            ("@name", nombre), ("@idCountry", idCountry?.ToString()), ("@excludeId", excludeId)) is long n ? n > 0 : null;
    }

    /// <summary>¿La provincia sigue existiendo?</summary>
    /// <returns>null si hubo un error de base de datos.</returns>
    public bool? Existe(int idProvince)
    {
        const string sql = "SELECT COUNT(*) FROM province WHERE id_province = @id";

        return Contar(sql, "validar existencia de provincia", ("@id", idProvince)) is long n ? n > 0 : null;
    }

    /// <summary>¿El país sigue existiendo en la tabla country?</summary>
    /// <returns>null si hubo un error de base de datos.</returns>
    public bool? ExistePais(int idCountry)
    {
        const string sql = "SELECT COUNT(*) FROM country WHERE id_country = @id";

        return Contar(sql, "validar país", ("@id", idCountry)) is long n ? n > 0 : null;
    }

    /// <summary>
    /// ¿Hay departamentos que apuntan a esta provincia?
    /// Sin este control quedarían departamentos huérfanos al eliminar.
    /// </summary>
    /// <returns>Cantidad de departamentos, o null si hubo un error de base de datos.</returns>
    public long? ContarDepartamentos(int idProvince)
    {
        const string sql = "SELECT COUNT(*) FROM department WHERE id_province = @id";

        return Contar(sql, "contar departamentos de la provincia", ("@id", idProvince));
    }

    private static long? Contar(string sql, string operacion, params (string Name, object? Value)[] parameters)
    {
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            foreach (var (name, value) in parameters)
            {
                cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
            }

            return Convert.ToInt64(cmd.ExecuteScalar());
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al {operacion}: {e.Message}");
            return null;
        }
    }

    private static int? ParseInt(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        return int.TryParse(value, out var n) ? n : null;
    }
}
