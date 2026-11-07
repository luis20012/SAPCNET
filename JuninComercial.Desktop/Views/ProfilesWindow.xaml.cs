using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using JuninComercial.Desktop.Data;
using JuninComercial.Desktop.Models;
using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Views;

public partial class ProfilesWindow : Window
{
    private const string ErrorConexion = "Verificá la conexión con la base de datos e intentá de nuevo.";

    private readonly ObservableCollection<Profile> _data = new();
    private readonly ProfileRepository _repo = new();
    private Profile? _seleccionado;

    public ProfilesWindow()
    {
        InitializeComponent();
        Table.ItemsSource = _data;
        CargarTabla();
    }

    private void CargarTabla()
    {
        _data.Clear();
        foreach (var p in _repo.ListarTodos()) _data.Add(p);
    }

    private void Table_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Table.SelectedItem is not Profile p) return;
        _seleccionado = p;
        TxtName.Text = p.Name;
        TxtDescription.Text = p.Description ?? string.Empty;
        ChkStatus.IsChecked = p.Status;
    }

    private void BtnCrear_Click(object sender, RoutedEventArgs e)
    {
        if (!TryValidar(null, out var nombre, out var desc)) return;

        if (!_repo.Insertar(new Profile { Name = nombre, Description = desc, Status = ChkStatus.IsChecked == true }))
        { ShowError($"No se pudo crear el perfil. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnModificar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná un perfil para modificar."); return; }
        if (!TryValidar(_seleccionado.IdProfile, out var nombre, out var desc)) return;

        if (!_repo.Actualizar(new Profile { IdProfile = _seleccionado.IdProfile, Name = nombre, Description = desc, Status = ChkStatus.IsChecked == true }))
        { ShowError($"No se pudo modificar el perfil. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnEliminar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná un perfil para eliminar."); return; }

        var usuarios = _repo.ContarUsuarios(_seleccionado.IdProfile);
        if (usuarios == null) { ShowError($"No se pudo verificar. {ErrorConexion}"); return; }

        var msg = usuarios > 0
            ? $"¿Eliminar \"{_seleccionado.Name}\"?\nSe eliminarán {usuarios} asignación(es) de usuario."
            : $"¿Eliminar \"{_seleccionado.Name}\"?";

        if (MessageBox.Show(msg, "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        if (!_repo.Eliminar(_seleccionado.IdProfile))
        { ShowError($"No se pudo eliminar el perfil. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnLimpiar_Click(object sender, RoutedEventArgs e) => Limpiar();
    private void BtnVolver_Click(object sender, RoutedEventArgs e) { new MainWindow().Show(); Close(); }

    private bool TryValidar(int? excludeId, out string nombre, out string? desc)
    {
        var result = ProfileValidator.Validate(TxtName.Text, TxtDescription.Text);
        nombre = result.Name;
        desc = result.Description;
        var errores = result.Errors;

        if (errores.Count == 0)
        {
            var repetido = _repo.ExisteNombre(nombre, excludeId);
            if (repetido == null) { ShowError($"No se pudieron verificar los datos. {ErrorConexion}"); return false; }
            if (repetido == true) errores.Add($"Ya existe un perfil llamado \"{nombre}\".");
        }

        if (errores.Count > 0)
        { MessageBox.Show(string.Join(Environment.NewLine, errores), "Revisá los datos", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

        return true;
    }

    private void Limpiar()
    {
        TxtName.Clear(); TxtDescription.Clear(); ChkStatus.IsChecked = true;
        _seleccionado = null; Table.SelectedItem = null;
    }

    private static void ShowAlert(string msg) => MessageBox.Show(msg, "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    private static void ShowError(string msg) => MessageBox.Show(msg, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
}
