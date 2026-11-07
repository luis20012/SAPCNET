using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using JuninComercial.Desktop.Data;
using JuninComercial.Desktop.Models;

namespace JuninComercial.Desktop.Views;

public partial class UserProfilesWindow : Window
{
    private const string ErrorConexion = "Verificá la conexión con la base de datos e intentá de nuevo.";

    private readonly ObservableCollection<UserProfile> _data = new();
    private readonly UserProfileRepository _repo = new();
    private UserProfile? _seleccionado;

    public UserProfilesWindow()
    {
        InitializeComponent();
        Table.ItemsSource = _data;
        CmbUser.ItemsSource = _repo.ListarUsuarios();
        CmbProfile.ItemsSource = _repo.ListarPerfiles();
        CargarTabla();
    }

    private void CargarTabla()
    {
        _data.Clear();
        foreach (var up in _repo.ListarTodos()) _data.Add(up);
    }

    private void Table_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Table.SelectedItem is not UserProfile up) return;
        _seleccionado = up;
        CmbUser.SelectedValue = up.IdUser;
        CmbProfile.SelectedValue = up.IdProfile;
    }

    private void BtnAsignar_Click(object sender, RoutedEventArgs e)
    {
        if (CmbUser.SelectedValue is not int idUser) { ShowAlert("Seleccioná un usuario."); return; }
        if (CmbProfile.SelectedValue is not int idProfile) { ShowAlert("Seleccioná un perfil."); return; }

        var existe = _repo.Existe(idUser, idProfile);
        if (existe == null) { ShowError($"No se pudo verificar. {ErrorConexion}"); return; }
        if (existe == true) { ShowAlert("Esta asignación ya existe."); return; }

        if (!_repo.Insertar(idUser, idProfile))
        { ShowError($"No se pudo asignar el perfil. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnQuitar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná una asignación para quitar."); return; }

        if (MessageBox.Show($"¿Quitar \"{_seleccionado.ProfileName}\" de \"{_seleccionado.UserName}\"?", "Confirmar",
            MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        if (!_repo.Eliminar(_seleccionado.IdUser, _seleccionado.IdProfile))
        { ShowError($"No se pudo quitar la asignación. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnLimpiar_Click(object sender, RoutedEventArgs e) => Limpiar();
    private void BtnVolver_Click(object sender, RoutedEventArgs e) { new MainWindow().Show(); Close(); }

    private void Limpiar()
    {
        CmbUser.SelectedIndex = -1; CmbProfile.SelectedIndex = -1;
        _seleccionado = null; Table.SelectedItem = null;
    }

    private static void ShowAlert(string msg) => MessageBox.Show(msg, "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    private static void ShowError(string msg) => MessageBox.Show(msg, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
}
