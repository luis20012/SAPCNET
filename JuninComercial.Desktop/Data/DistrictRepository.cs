using System.Collections.Generic;
using JuninComercial.Desktop.Models;
using MySqlConnector;

namespace JuninComercial.Desktop.Data;

/// <summary>
/// CRUD de distritos + consultas de validación.
/// </summary>
public class DistrictRepository
{
    public List<District> ListarTodos()
    {
        var lista = new List<District>();
        const string sql = """
            SELECT d.id_district, d.name, d.id_department, dep.name AS department_name
            FROM district d
            LEFT JOIN department dep ON dep.id_department = d.id_department
            ORDER BY d.name
            """;

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            var ordDep = reader.GetOrdinal("id_department");
            var ordDepName = reader.GetOrdinal("department_name");

            while (reader.Read())
            {
                lista.Add(new District
                {
                    IdDistrict = reader.GetInt32("id_district"),
                    Name = reader.IsDBNull(reader.GetOrdinal("name")) ? string.Empty : reader.GetString("name"),
                    IdDepartment = reader.IsDBNull(ordDep) ? null : reader.GetInt32(ordDep),
                    DepartmentName = reader.IsDBNull(ordDepName) ? null : reader.GetString(ordDepName),
                });
            }
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al listar distritos: {e.Message}");
        }

        return lista;
    }

    /// <returns>true si se insertó correctamente; false si hubo un error de base de datos.</returns>
    public bool Insertar(District d)
    {
        const string sql = """
            INSERT INTO district (name, id_department, date_create)
            VALUES (@name, @idDepartment, NOW())
            """;

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", d.Name);
            cmd.Parameters.AddWithValue("@idDepartment", (object?)d.IdDepartment ?? DBNull.Value);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al insertar distrito: {e.Message}");
            return false;
        }
    }

    /// <returns>true si se actualizó correctamente; false si hubo un error de base de datos.</returns>
    public bool Actualizar(District d)
    {
        const string sql = """
            UPDATE district
            SET name = @name, id_department = @idDepartment, date_update = NOW()
            WHERE id_district = @id
            """;

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", d.Name);
            cmd.Parameters.AddWithValue("@idDepartment", (object?)d.IdDepartment ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@id", d.IdDistrict);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al actualizar distrito: {e.Message}");
            return false;
        }
    }

    /// <returns>true si se eliminó correctamente; false si hubo un error de base de datos.</returns>
    public bool Eliminar(int idDistrict)
    {
        const string sql = "DELETE FROM district WHERE id_district = @id";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idDistrict);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al eliminar distrito: {e.Message}");
            return false;
        }
    }

    /// <summary>¿Hay otro distrito con este nombre en el mismo departamento (sin distinguir mayúsculas)?</summary>
    /// <returns>null si hubo un error de base de datos.</returns>
    public bool? ExisteNombreEnDepartamento(string nombre, int? idDepartment, int? excludeId)
    {
        const string sql = """
            SELECT COUNT(*) FROM district
            WHERE UPPER(name) = UPPER(@name)
              AND id_department <=> @idDepartment
              AND (@excludeId IS NULL OR id_district <> @excludeId)
            """;

        return Contar(sql, "validar nombre de distrito",
            ("@name", nombre), ("@idDepartment", idDepartment), ("@excludeId", excludeId)) is long n ? n > 0 : null;
    }

    /// <summary>¿El distrito sigue existiendo?</summary>
    /// <returns>null si hubo un error de base de datos.</returns>
    public bool? Existe(int idDistrict)
    {
        const string sql = "SELECT COUNT(*) FROM district WHERE id_district = @id";

        return Contar(sql, "validar existencia de distrito", ("@id", idDistrict)) is long n ? n > 0 : null;
    }

    /// <summary>¿El departamento sigue existiendo en la tabla department?</summary>
    /// <returns>null si hubo un error de base de datos.</returns>
    public bool? ExisteDepartamento(int idDepartment)
    {
        const string sql = "SELECT COUNT(*) FROM department WHERE id_department = @id";

        return Contar(sql, "validar departamento", ("@id", idDepartment)) is long n ? n > 0 : null;
    }

    public List<Department> ListarDepartamentos()
    {
        var lista = new List<Department>();
        const string sql = "SELECT id_department, name FROM department ORDER BY name";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Department
                {
                    IdDepartment = reader.GetInt32("id_department"),
                    Name = reader.GetString("name"),
                });
            }
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al listar departamentos: {e.Message}");
        }

        return lista;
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
}
