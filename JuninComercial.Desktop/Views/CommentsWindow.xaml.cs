using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using JuninComercial.Desktop.Data;
using JuninComercial.Desktop.Models;
using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Views;

public partial class CommentsWindow : Window
{
    private const string ErrorConexion = "Verificá la conexión con la base de datos e intentá de nuevo.";

    private readonly ObservableCollection<Comment> _data = new();
    private readonly CommentRepository _repo = new();
    private Comment? _seleccionado;

    public CommentsWindow()
    {
        InitializeComponent();
        Table.ItemsSource = _data;
        CmbEntity.ItemsSource = _repo.ListarEntidades();
        CargarTabla();
    }

    private void CargarTabla()
    {
        _data.Clear();
        foreach (var c in _repo.ListarTodos()) _data.Add(c);
    }

    private void Table_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Table.SelectedItem is not Comment c) return;
        _seleccionado = c;
        TxtContent.Text = c.Content;
        CmbEntity.SelectedValue = c.IdEntity;
    }

    private void BtnCrear_Click(object sender, RoutedEventArgs e)
    {
        if (!TryValidar(out var content, out var idEntity)) return;

        if (!_repo.Insertar(new Comment { Content = content, IdEntity = idEntity!.Value }))
        { ShowError($"No se pudo crear el comentario. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnModificar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná un comentario para modificar."); return; }
        if (!TryValidar(out var content, out var idEntity)) return;

        if (content == _seleccionado.Content && idEntity == _seleccionado.IdEntity)
        { ShowAlert("No hay cambios para guardar."); return; }

        if (!_repo.Actualizar(new Comment { IdComment = _seleccionado.IdComment, Content = content, IdEntity = idEntity!.Value }))
        { ShowError($"No se pudo modificar el comentario. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnEliminar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná un comentario para eliminar."); return; }

        if (MessageBox.Show("¿Eliminar este comentario?", "Confirmar",
            MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        if (!_repo.Eliminar(_seleccionado.IdComment))
        { ShowError($"No se pudo eliminar el comentario. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnLimpiar_Click(object sender, RoutedEventArgs e) => Limpiar();
    private void BtnVolver_Click(object sender, RoutedEventArgs e) { new MainWindow().Show(); Close(); }

    private bool TryValidar(out string content, out int? idEntity)
    {
        idEntity = CmbEntity.SelectedValue as int?;
        var result = CommentValidator.Validate(TxtContent.Text, idEntity);
        content = result.Content;
        idEntity = result.IdEntity;
        var errores = result.Errors;

        if (errores.Count > 0)
        { MessageBox.Show(string.Join(Environment.NewLine, errores), "Revisá los datos", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

        return true;
    }

    private void Limpiar()
    {
        TxtContent.Clear(); CmbEntity.SelectedIndex = -1;
        _seleccionado = null; Table.SelectedItem = null;
    }

    private static void ShowAlert(string msg) => MessageBox.Show(msg, "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    private static void ShowError(string msg) => MessageBox.Show(msg, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
}
