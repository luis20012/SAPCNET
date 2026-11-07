using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using JuninComercial.Desktop.Data;
using JuninComercial.Desktop.Models;
using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Views;

public partial class EstablishmentsWindow : Window
{
    private const string ErrorConexion = "Verificá la conexión con la base de datos e intentá de nuevo.";

    private readonly ObservableCollection<Establishment> _data = new();
    private readonly EstablishmentRepository _repo = new();
    private Establishment? _seleccionado;

    public EstablishmentsWindow()
    {
        InitializeComponent();
        Table.ItemsSource = _data;
        CmbDepartment.ItemsSource = _repo.ListarDepartamentos();
        CmbZone.ItemsSource = _repo.ListarZonas();
        CargarTabla();
    }

    private void CargarTabla()
    {
        _data.Clear();
        foreach (var est in _repo.ListarTodos()) _data.Add(est);
    }

    private void Table_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Table.SelectedItem is not Establishment est) return;
        _seleccionado = est;
        TxtName.Text = est.Name;
        TxtStreet.Text = est.Street;
        CmbDepartment.SelectedValue = est.IdDepartment;
        CmbZone.SelectedValue = est.IdZone;
    }

    private void BtnCrear_Click(object sender, RoutedEventArgs e)
    {
        if (!TryValidar(null, out var nombre, out var street, out var idDept, out var idZone)) return;

        var est = new Establishment { Name = nombre, IdDepartment = idDept!.Value, IdZone = idZone!.Value };
        if (!_repo.Insertar(est, street))
        { ShowError($"No se pudo crear el establecimiento. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnModificar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná un establecimiento para modificar."); return; }
        if (!TryValidar(_seleccionado.IdEstablishment, out var nombre, out var street, out var idDept, out var idZone)) return;

        if (nombre == _seleccionado.Name && street == _seleccionado.Street
            && idDept == _seleccionado.IdDepartment && idZone == _seleccionado.IdZone)
        { ShowAlert("No hay cambios para guardar."); return; }

        var est = new Establishment
        {
            IdEstablishment = _seleccionado.IdEstablishment,
            Name = nombre,
            IdDepartment = idDept!.Value,
            IdAddress = _seleccionado.IdAddress,
            IdZone = idZone!.Value,
        };
        if (!_repo.Actualizar(est, street))
        { ShowError($"No se pudo modificar el establecimiento. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnEliminar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná un establecimiento para eliminar."); return; }

        if (MessageBox.Show($"¿Eliminar \"{_seleccionado.Name}\"?", "Confirmar",
            MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        if (!_repo.Eliminar(_seleccionado.IdEstablishment, _seleccionado.IdAddress))
        { ShowError($"No se pudo eliminar el establecimiento. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnLimpiar_Click(object sender, RoutedEventArgs e) => Limpiar();
    private void BtnVolver_Click(object sender, RoutedEventArgs e) { new MainWindow().Show(); Close(); }

    private bool TryValidar(int? excludeId, out string nombre, out string street, out int? idDept, out int? idZone)
    {
        idDept = CmbDepartment.SelectedValue as int?;
        idZone = CmbZone.SelectedValue as int?;

        var result = EstablishmentValidator.Validate(TxtName.Text, TxtStreet.Text, idDept, idZone);
        nombre = result.Nombre;
        street = result.Street;
        idDept = result.IdDepartment;
        idZone = result.IdZone;
        var errores = result.Errors;

        if (errores.Count == 0)
        {
            var repetido = _repo.ExisteNombre(nombre, excludeId);
            if (repetido == null) { ShowError($"No se pudieron verificar los datos. {ErrorConexion}"); return false; }
            if (repetido == true) errores.Add($"Ya existe un establecimiento llamado \"{nombre}\".");
        }

        if (errores.Count > 0)
        { MessageBox.Show(string.Join(Environment.NewLine, errores), "Revisá los datos", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

        return true;
    }

    private void Limpiar()
    {
        TxtName.Clear(); TxtStreet.Clear();
        CmbDepartment.SelectedIndex = -1; CmbZone.SelectedIndex = -1;
        _seleccionado = null; Table.SelectedItem = null;
    }

    private static void ShowAlert(string msg) => MessageBox.Show(msg, "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    private static void ShowError(string msg) => MessageBox.Show(msg, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
}
