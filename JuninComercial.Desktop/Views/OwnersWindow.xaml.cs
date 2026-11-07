using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using JuninComercial.Desktop.Data;
using JuninComercial.Desktop.Models;
using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Views;

public partial class OwnersWindow : Window
{
    private const string ErrorConexion = "Verificá la conexión con la base de datos e intentá de nuevo.";

    private readonly ObservableCollection<Owner> _data = new();
    private readonly OwnerRepository _repo = new();
    private Owner? _seleccionado;

    public OwnersWindow()
    {
        InitializeComponent();
        Table.ItemsSource = _data;
        CargarTabla();
    }

    private void CargarTabla()
    {
        _data.Clear();
        foreach (var o in _repo.ListarTodos()) _data.Add(o);
    }

    private void Table_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Table.SelectedItem is not Owner o) return;
        _seleccionado = o;
        TxtName.Text = o.Name;
        TxtPhone.Text = o.Phone;
        TxtEmail.Text = o.Email ?? string.Empty;
        TxtCuit.Text = o.Cuit.ToString();
        TxtAddress.Text = o.Address;
    }

    private void BtnCrear_Click(object sender, RoutedEventArgs e)
    {
        if (!TryValidar(null, out var nombre, out var phone, out var email, out var cuit, out var address)) return;

        if (!_repo.Insertar(new Owner { Name = nombre, Phone = phone, Email = email, Cuit = cuit!.Value, Address = address }))
        { ShowError($"No se pudo crear el propietario. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnModificar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná un propietario para modificar."); return; }
        if (!TryValidar(_seleccionado.IdOwner, out var nombre, out var phone, out var email, out var cuit, out var address)) return;

        if (nombre == _seleccionado.Name && phone == _seleccionado.Phone
            && email == _seleccionado.Email && cuit == _seleccionado.Cuit && address == _seleccionado.Address)
        { ShowAlert("No hay cambios para guardar."); return; }

        if (!_repo.Actualizar(new Owner { IdOwner = _seleccionado.IdOwner, Name = nombre, Phone = phone, Email = email, Cuit = cuit!.Value, Address = address }))
        { ShowError($"No se pudo modificar el propietario. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnEliminar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná un propietario para eliminar."); return; }

        var adjuntos = _repo.ContarAdjuntos(_seleccionado.IdOwner);
        if (adjuntos == null) { ShowError($"No se pudo verificar. {ErrorConexion}"); return; }
        if (adjuntos > 0) { ShowAlert($"No se puede eliminar \"{_seleccionado.Name}\": tiene {adjuntos} adjunto(s) asociado(s)."); return; }

        if (MessageBox.Show($"¿Eliminar \"{_seleccionado.Name}\"?", "Confirmar",
            MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        if (!_repo.Eliminar(_seleccionado.IdOwner))
        { ShowError($"No se pudo eliminar el propietario. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnLimpiar_Click(object sender, RoutedEventArgs e) => Limpiar();
    private void BtnVolver_Click(object sender, RoutedEventArgs e) { new MainWindow().Show(); Close(); }

    private bool TryValidar(int? excludeId, out string nombre, out string phone, out string? email, out int? cuit, out string address)
    {
        var result = OwnerValidator.Validate(TxtName.Text, TxtPhone.Text, TxtEmail.Text, TxtCuit.Text, TxtAddress.Text);
        nombre = result.Nombre;
        phone = result.Phone;
        email = result.Email;
        cuit = result.Cuit;
        address = result.Address;
        var errores = result.Errors;

        if (errores.Count == 0)
        {
            var repetido = _repo.ExisteNombre(nombre, excludeId);
            if (repetido == null) { ShowError($"No se pudieron verificar los datos. {ErrorConexion}"); return false; }
            if (repetido == true) errores.Add($"Ya existe un propietario llamado \"{nombre}\".");
        }

        if (errores.Count > 0)
        { MessageBox.Show(string.Join(Environment.NewLine, errores), "Revisá los datos", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

        return true;
    }

    private void Limpiar()
    {
        TxtName.Clear(); TxtPhone.Clear(); TxtEmail.Clear();
        TxtCuit.Clear(); TxtAddress.Clear();
        _seleccionado = null; Table.SelectedItem = null;
    }

    private static void ShowAlert(string msg) => MessageBox.Show(msg, "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    private static void ShowError(string msg) => MessageBox.Show(msg, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
}
