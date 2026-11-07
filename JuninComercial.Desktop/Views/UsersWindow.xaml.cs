using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using JuninComercial.Desktop.Data;
using JuninComercial.Desktop.Models;
using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Views;

public partial class UsersWindow : Window
{
    private const string ErrorConexion = "Verificá la conexión con la base de datos e intentá de nuevo.";

    private readonly ObservableCollection<User> _data = new();
    private readonly UserRepository _repo = new();
    private User? _seleccionado;

    public UsersWindow()
    {
        InitializeComponent();
        Table.ItemsSource = _data;
        CargarTabla();
    }

    private void CargarTabla()
    {
        _data.Clear();
        foreach (var u in _repo.ListarTodos()) _data.Add(u);
    }

    private void Table_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Table.SelectedItem is not User u) return;
        _seleccionado = u;
        TxtFirstName.Text = u.FirstName;
        TxtLastName.Text = u.LastName ?? string.Empty;
        TxtEmail.Text = u.Email;
        TxtPhone.Text = u.Phone ?? string.Empty;
    }

    private void BtnCrear_Click(object sender, RoutedEventArgs e)
    {
        if (!TryValidar(null, out var fn, out var ln, out var email, out var phone)) return;

        if (!_repo.Insertar(new User { FirstName = fn, LastName = ln, Email = email, Phone = phone }))
        { ShowError($"No se pudo crear el usuario. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnModificar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná un usuario para modificar."); return; }
        if (!TryValidar(_seleccionado.IdUser, out var fn, out var ln, out var email, out var phone)) return;

        if (fn == _seleccionado.FirstName && ln == _seleccionado.LastName
            && email == _seleccionado.Email && phone == _seleccionado.Phone)
        { ShowAlert("No hay cambios para guardar."); return; }

        if (!_repo.Actualizar(new User { IdUser = _seleccionado.IdUser, FirstName = fn, LastName = ln, Email = email, Phone = phone, IdState = _seleccionado.IdState }))
        { ShowError($"No se pudo modificar el usuario. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnEliminar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná un usuario para eliminar."); return; }

        if (MessageBox.Show($"¿Eliminar \"{_seleccionado.NombreCompleto}\"?\nSe eliminarán también sus asignaciones de perfil.", "Confirmar",
            MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        if (!_repo.Eliminar(_seleccionado.IdUser))
        { ShowError($"No se pudo eliminar el usuario. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnLimpiar_Click(object sender, RoutedEventArgs e) => Limpiar();
    private void BtnVolver_Click(object sender, RoutedEventArgs e) { new MainWindow().Show(); Close(); }

    private bool TryValidar(int? excludeId, out string fn, out string? ln, out string email, out string? phone)
    {
        var result = UserValidator.Validate(TxtFirstName.Text, TxtLastName.Text, TxtEmail.Text, TxtPhone.Text);
        fn = result.FirstName;
        ln = result.LastName;
        email = result.Email;
        phone = result.Phone;
        var errores = result.Errors;

        if (errores.Count == 0)
        {
            var repetido = _repo.ExisteEmail(email, excludeId);
            if (repetido == null) { ShowError($"No se pudieron verificar los datos. {ErrorConexion}"); return false; }
            if (repetido == true) errores.Add($"Ya existe un usuario con email \"{email}\".");
        }

        if (errores.Count > 0)
        { MessageBox.Show(string.Join(Environment.NewLine, errores), "Revisá los datos", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

        return true;
    }

    private void Limpiar()
    {
        TxtFirstName.Clear(); TxtLastName.Clear(); TxtEmail.Clear(); TxtPhone.Clear();
        _seleccionado = null; Table.SelectedItem = null;
    }

    private static void ShowAlert(string msg) => MessageBox.Show(msg, "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    private static void ShowError(string msg) => MessageBox.Show(msg, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
}
