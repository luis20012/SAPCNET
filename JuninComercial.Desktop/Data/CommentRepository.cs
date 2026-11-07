using System.Collections.Generic;
using JuninComercial.Desktop.Models;
using MySqlConnector;

namespace JuninComercial.Desktop.Data;

public class CommentRepository
{
    public List<Comment> ListarTodos()
    {
        var lista = new List<Comment>();
        const string sql = """
            SELECT c.id_comment, c.content, c.id_entity, c.date_create,
                   e.name AS entity_name
            FROM comment c
            LEFT JOIN entity e ON e.id_entity = c.id_entity
            ORDER BY c.date_create DESC
            """;

        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            var ordName = reader.GetOrdinal("entity_name");

            while (reader.Read())
            {
                lista.Add(new Comment
                {
                    IdComment = reader.GetInt32("id_comment"),
                    Content = reader.GetString("content"),
                    IdEntity = reader.GetInt32("id_entity"),
                    EntityName = reader.IsDBNull(ordName) ? string.Empty : reader.GetString(ordName),
                    DateCreate = reader.GetDateTime("date_create").ToString("dd/MM/yyyy HH:mm"),
                });
            }
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al listar comentarios: {e.Message}"); }

        return lista;
    }

    public bool Insertar(Comment c)
    {
        const string sql = "INSERT INTO comment (content, id_entity, id_user_create, date_create) VALUES (@content, @entity, 0, NOW())";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@content", c.Content);
            cmd.Parameters.AddWithValue("@entity", c.IdEntity);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al insertar comentario: {e.Message}"); return false; }
    }

    public bool Actualizar(Comment c)
    {
        const string sql = "UPDATE comment SET content = @content, id_entity = @entity, date_update = NOW() WHERE id_comment = @id";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@content", c.Content);
            cmd.Parameters.AddWithValue("@entity", c.IdEntity);
            cmd.Parameters.AddWithValue("@id", c.IdComment);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al actualizar comentario: {e.Message}"); return false; }
    }

    public bool Eliminar(int id)
    {
        const string sql = "DELETE FROM comment WHERE id_comment = @id";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al eliminar comentario: {e.Message}"); return false; }
    }

    public List<Entity> ListarEntidades()
    {
        var lista = new List<Entity>();
        const string sql = "SELECT id_entity, name FROM entity ORDER BY name";
        try
        {
            using var conn = DatabaseConnectionFactory.Create();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                lista.Add(new Entity { IdEntity = reader.GetInt32("id_entity"), Name = reader.GetString("name") });
        }
        catch (MySqlException e) { System.Diagnostics.Debug.WriteLine($"Error al listar entidades: {e.Message}"); }
        return lista;
    }
}
