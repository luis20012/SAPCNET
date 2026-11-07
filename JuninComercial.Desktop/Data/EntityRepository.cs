using System.Collections.Generic;
using JuninComercial.Desktop.Models;
using MySqlConnector;

namespace JuninComercial.Desktop.Data;

/// <summary>
/// CRUD de entidades comerciales + consultas de validación.
/// entity tiene FK a dimension, zone, address, state.
/// La relación con categorías es vía entity_category (tabla intermedia).
/// Nota: entity.id_entity_category se ignora (diseño legacy); las categorías
/// se manejan por entity_category.id_entity.
/// </summary>
public class EntityRepository
{
    public List<Entity> ListarTodas()
    {
        var lista = new List<Entity>();
        const string sql = """
            SELECT e.id_entity, e.name, e.description, e.phone, e.email, e.www, e.link,
                   e.id_dimension, e.id_zone, e.id_address, e.id_state,
                   d.name AS dimension_name, z.name AS zone_name,
                   a.street AS address_street, s.name AS state_name
            FROM entity e
            LEFT JOIN dimension d ON d.id_dimension = e.id_dimension
            LEFT JOIN zone z ON z.id_zone = e.id_zone
            LEFT JOIN address a ON a.id_address = e.id_address
            LEFT JOIN state s ON s.id_state = e.id_state
            ORDER BY e.name
            """;

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(ReadEntity(reader));
            }
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al listar entidades: {e.Message}");
        }

        return lista;
    }

    /// <returns>true si se insertó correctamente.</returns>
    public bool Insertar(Entity ent)
    {
        // id_entity_category se pone en 0 (campo legacy, no se usa realmente para la relación M2M)
        const string sql = """
            INSERT INTO entity (name, description, phone, email, www, link,
                                id_entity_category, id_dimension, id_zone, id_address, id_state, date_create)
            VALUES (@name, @description, @phone, @email, @www, @link,
                    0, @idDimension, @idZone, @idAddress, @idState, NOW())
            """;

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            AddCommonParameters(cmd, ent);
            cmd.ExecuteNonQuery();
            ent.IdEntity = (int)cmd.LastInsertedId;
            return true;
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al insertar entidad: {e.Message}");
            return false;
        }
    }

    public bool Actualizar(Entity ent)
    {
        const string sql = """
            UPDATE entity
            SET name = @name, description = @description, phone = @phone,
                email = @email, www = @www, link = @link,
                id_dimension = @idDimension, id_zone = @idZone,
                id_address = @idAddress, id_state = @idState, date_update = NOW()
            WHERE id_entity = @id
            """;

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            AddCommonParameters(cmd, ent);
            cmd.Parameters.AddWithValue("@id", ent.IdEntity);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al actualizar entidad: {e.Message}");
            return false;
        }
    }

    public bool Eliminar(int idEntity)
    {
        // Primero eliminar relaciones en entity_category
        const string sqlCat = "DELETE FROM entity_category WHERE id_entity = @id";
        const string sql = "DELETE FROM entity WHERE id_entity = @id";

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmdCat = new MySqlCommand(sqlCat, conn);
            cmdCat.Parameters.AddWithValue("@id", idEntity);
            cmdCat.ExecuteNonQuery();

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idEntity);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e)
        {
            System.Diagnostics.Debug.WriteLine($"Error al eliminar entidad: {e.Message}");
            return false;
        }
    }

    public bool? ExisteNombre(string nombre, int? excludeId)
    {
        const string sql = """
            SELECT COUNT(*) FROM entity
            WHERE UPPER(name) = UPPER(@name)
              AND (@excludeId IS NULL OR id_entity <> @excludeId)
            """;

        return Contar(sql, "validar nombre de entidad",
            ("@name", nombre), ("@excludeId", excludeId)) is long n ? n > 0 : null;
    }

    private static Entity ReadEntity(MySqlDataReader reader)
    {
        var ordDesc = reader.GetOrdinal("description");
        var ordPhone = reader.GetOrdinal("phone");
        var ordEmail = reader.GetOrdinal("email");
        var ordWww = reader.GetOrdinal("www");
        var ordLink = reader.GetOrdinal("link");
        var ordDimName = reader.GetOrdinal("dimension_name");
        var ordZoneName = reader.GetOrdinal("zone_name");
        var ordAddrStreet = reader.GetOrdinal("address_street");
        var ordStateName = reader.GetOrdinal("state_name");

        return new Entity
        {
            IdEntity = reader.GetInt32("id_entity"),
            Name = reader.GetString("name"),
            Description = reader.IsDBNull(ordDesc) ? null : reader.GetString(ordDesc),
            Phone = reader.IsDBNull(ordPhone) ? null : reader.GetString(ordPhone),
            Email = reader.IsDBNull(ordEmail) ? null : reader.GetString(ordEmail),
            Www = reader.IsDBNull(ordWww) ? null : reader.GetString(ordWww),
            Link = reader.IsDBNull(ordLink) ? null : reader.GetString(ordLink),
            IdDimension = reader.GetInt32("id_dimension"),
            IdZone = reader.GetInt32("id_zone"),
            IdAddress = reader.GetInt32("id_address"),
            IdState = reader.GetInt32("id_state"),
            DimensionName = reader.IsDBNull(ordDimName) ? null : reader.GetString(ordDimName),
            ZoneName = reader.IsDBNull(ordZoneName) ? null : reader.GetString(ordZoneName),
            AddressStreet = reader.IsDBNull(ordAddrStreet) ? null : reader.GetString(ordAddrStreet),
            StateName = reader.IsDBNull(ordStateName) ? null : reader.GetString(ordStateName),
        };
    }

    private static void AddCommonParameters(MySqlCommand cmd, Entity ent)
    {
        cmd.Parameters.AddWithValue("@name", ent.Name);
        cmd.Parameters.AddWithValue("@description", (object?)ent.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@phone", (object?)ent.Phone ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@email", (object?)ent.Email ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@www", (object?)ent.Www ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@link", (object?)ent.Link ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@idDimension", ent.IdDimension);
        cmd.Parameters.AddWithValue("@idZone", ent.IdZone);
        cmd.Parameters.AddWithValue("@idAddress", ent.IdAddress);
        cmd.Parameters.AddWithValue("@idState", ent.IdState);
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
