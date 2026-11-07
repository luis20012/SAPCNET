using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using JuninComercial.Desktop.Data;
using JuninComercial.Desktop.Models;
using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Views;

public partial class SuppliersWindow : Window
{
    private const string ErrorConexion = "Verificá la conexión con la base de datos e intentá de nuevo.";

    private readonly ObservableCollection<Supplier> _data = new();
    private readonly SupplierRepository _repo = new();
    private Supplier? _seleccionado;

    public SuppliersWindow()
    {
        InitializeComponent();
        Table.ItemsSource = _data;
        CargarTabla();
    }

    private void CargarTabla()
    {
        _data.Clear();
        foreach (var s in _repo.ListarTodos()) _data.Add(s);
    }

    private void Table_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Table.SelectedItem is not Supplier s) return;
        _seleccionado = s;
        TxtName.Text = s.Name;
        TxtCuit.Text = s.Cuit;
        TxtPhone.Text = s.Phone ?? string.Empty;
    }

    private void BtnCrear_Click(object sender, RoutedEventArgs e)
    {
        if (!TryValidar(null, out var nombre, out var cuit, out var phone)) return;

        if (!_repo.Insertar(new Supplier { Name = nombre, Cuit = cuit, Phone = phone }))
        { ShowError($"No se pudo crear el proveedor. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnModificar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná un proveedor para modificar."); return; }
        if (!TryValidar(_seleccionado.IdSupplier, out var nombre, out var cuit, out var phone)) return;

        if (nombre == _seleccionado.Name && cuit == _seleccionado.Cuit && phone == _seleccionado.Phone)
        { ShowAlert("No hay cambios para guardar."); return; }

        if (!_repo.Actualizar(new Supplier { IdSupplier = _seleccionado.IdSupplier, Name = nombre, Cuit = cuit, Phone = phone }))
        { ShowError($"No se pudo modificar el proveedor. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnEliminar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná un proveedor para eliminar."); return; }

        if (MessageBox.Show($"¿Eliminar \"{_seleccionado.Name}\"?", "Confirmar",
            MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        if (!_repo.Eliminar(_seleccionado.IdSupplier))
        { ShowError($"No se pudo eliminar el proveedor. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnLimpiar_Click(object sender, RoutedEventArgs e) => Limpiar();
    private void BtnVolver_Click(object sender, RoutedEventArgs e) { new MainWindow().Show(); Close(); }

    private bool TryValidar(int? excludeId, out string nombre, out string cuit, out string? phone)
    {
        var result = SupplierValidator.Validate(TxtName.Text, TxtCuit.Text, TxtPhone.Text);
        nombre = result.Nombre;
        cuit = result.Cuit;
        phone = result.Phone;
        var errores = result.Errors;

        if (errores.Count == 0)
        {
            var repetidoNombre = _repo.ExisteNombre(nombre, excludeId);
            if (repetidoNombre == null) { ShowError($"No se pudieron verificar los datos. {ErrorConexion}"); return false; }
            if (repetidoNombre == true) errores.Add($"Ya existe un proveedor llamado \"{nombre}\".");
        }

        if (errores.Count == 0)
        {
            var repetidoCuit = _repo.ExisteCuit(cuit, excludeId);
            if (repetidoCuit == null) { ShowError($"No se pudieron verificar los datos. {ErrorConexion}"); return false; }
            if (repetidoCuit == true) errores.Add($"Ya existe un proveedor con CUIT \"{cuit}\".");
        }

        if (errores.Count > 0)
        { MessageBox.Show(string.Join(Environment.NewLine, errores), "Revisá los datos", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

        return true;
    }

    private void Limpiar()
    {
        TxtName.Clear(); TxtCuit.Clear(); TxtPhone.Clear();
        _seleccionado = null; Table.SelectedItem = null;
    }

    private static void ShowAlert(string msg) => MessageBox.Show(msg, "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    private static void ShowError(string msg) => MessageBox.Show(msg, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
}
