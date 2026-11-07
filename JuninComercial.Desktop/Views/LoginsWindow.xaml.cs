using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using JuninComercial.Desktop.Data;
using JuninComercial.Desktop.Models;
using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Views;

public partial class LoginsWindow : Window
{
    private const string ErrorConexion = "Verificá la conexión con la base de datos e intentá de nuevo.";

    private readonly ObservableCollection<Login> _data = new();
    private readonly LoginRepository _repo = new();
    private Login? _seleccionado;

    public LoginsWindow()
    {
        InitializeComponent();
        Table.ItemsSource = _data;
        CargarTabla();
    }

    private void CargarTabla()
    {
        _data.Clear();
        foreach (var l in _repo.ListarTodos()) _data.Add(l);
    }

    private void Table_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Table.SelectedItem is not Login l) return;
        _seleccionado = l;
        TxtName.Text = l.Name;
        TxtPassword.Text = l.Password;
        TxtUserType.Text = l.UserType;
        TxtLatitude.Text = l.Latitude.ToString(CultureInfo.InvariantCulture);
        TxtLongitude.Text = l.Longitude.ToString(CultureInfo.InvariantCulture);
    }

    private void BtnCrear_Click(object sender, RoutedEventArgs e)
    {
        if (!TryValidar(null, out var login)) return;

        if (!_repo.Insertar(login))
        { ShowError($"No se pudo crear la credencial. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnModificar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná una credencial para modificar."); return; }
        if (!TryValidar(_seleccionado.IdLogin, out var login)) return;

        login.IdLogin = _seleccionado.IdLogin;

        if (!_repo.Actualizar(login))
        { ShowError($"No se pudo modificar la credencial. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnEliminar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná una credencial para eliminar."); return; }

        if (MessageBox.Show($"¿Eliminar la credencial \"{_seleccionado.Name}\"?", "Confirmar",
            MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        if (!_repo.Eliminar(_seleccionado.IdLogin))
        { ShowError($"No se pudo eliminar la credencial. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnLimpiar_Click(object sender, RoutedEventArgs e) => Limpiar();
    private void BtnVolver_Click(object sender, RoutedEventArgs e) { new MainWindow().Show(); Close(); }

    private bool TryValidar(int? excludeId, out Login login)
    {
        login = new Login();
        var result = LoginValidator.Validate(TxtName.Text, TxtPassword.Text, TxtUserType.Text);
        var errores = result.Errors;

        // Latitud/longitud
        if (!double.TryParse(TxtLatitude.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var lat))
            errores.Add("La latitud debe ser un número válido.");
        if (!double.TryParse(TxtLongitude.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var lng))
            errores.Add("La longitud debe ser un número válido.");

        if (errores.Count == 0)
        {
            var repetido = _repo.ExisteNombre(result.Name, excludeId);
            if (repetido == null) { ShowError($"No se pudieron verificar los datos. {ErrorConexion}"); return false; }
            if (repetido == true) errores.Add($"Ya existe una credencial con usuario \"{result.Name}\".");
        }

        if (errores.Count > 0)
        { MessageBox.Show(string.Join(Environment.NewLine, errores), "Revisá los datos", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

        login.Name = result.Name;
        login.Password = result.Password;
        login.UserType = result.UserType;
        login.Latitude = lat;
        login.Longitude = lng;
        return true;
    }

    private void Limpiar()
    {
        TxtName.Clear(); TxtPassword.Clear(); TxtUserType.Clear();
        TxtLatitude.Clear(); TxtLongitude.Clear();
        _seleccionado = null; Table.SelectedItem = null;
    }

    private static void ShowAlert(string msg) => MessageBox.Show(msg, "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    private static void ShowError(string msg) => MessageBox.Show(msg, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
}
