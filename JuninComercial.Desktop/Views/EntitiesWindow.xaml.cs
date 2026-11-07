using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using JuninComercial.Desktop.Data;
using JuninComercial.Desktop.Models;
using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Views;

/// <summary>
/// ABM de entidades/comercios. El módulo central de la aplicación.
/// Al crear: se inserta primero la dirección (address) y luego la entidad con ese id_address.
/// Al editar: se actualiza la dirección y la entidad.
/// Al eliminar: se elimina la entidad (y sus entity_category) y la dirección.
/// </summary>
public partial class EntitiesWindow : Window
{
    private const string ErrorConexion = "Verificá la conexión con la base de datos e intentá de nuevo.";

    private readonly ObservableCollection<Entity> _data = new();
    private readonly EntityRepository _repo = new();
    private readonly AddressRepository _addressRepo = new();
    private readonly DimensionRepository _dimRepo = new();
    private readonly ZoneRepository _zoneRepo = new();
    private readonly StateRepository _stateRepo = new();

    private Entity? _seleccionado;

    public EntitiesWindow()
    {
        InitializeComponent();
        TableEntity.ItemsSource = _data;
        CargarCombos();
        CargarTabla();
    }

    private void CargarCombos()
    {
        CmbDimension.ItemsSource = _dimRepo.ListarTodas();
        CmbZone.ItemsSource = _zoneRepo.ListarTodas();
        CmbState.ItemsSource = _stateRepo.ListarTodos();
    }

    private void CargarTabla()
    {
        _data.Clear();
        foreach (var e in _repo.ListarTodas()) _data.Add(e);
    }

    private void TableEntity_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (TableEntity.SelectedItem is not Entity ent) return;

        _seleccionado = ent;
        TxtName.Text = ent.Name;
        TxtDescription.Text = ent.Description ?? string.Empty;
        TxtAddress.Text = ent.AddressStreet ?? string.Empty;
        TxtPhone.Text = ent.Phone ?? string.Empty;
        TxtEmail.Text = ent.Email ?? string.Empty;
        TxtWww.Text = ent.Www ?? string.Empty;
        CmbDimension.SelectedValue = ent.IdDimension;
        CmbZone.SelectedValue = ent.IdZone;
        CmbState.SelectedValue = ent.IdState;
    }

    private void BtnCrear_Click(object sender, RoutedEventArgs e)
    {
        if (!TryLeerFormulario(null, out var ent, out var direccion)) return;

        // 1. Crear dirección
        var idAddress = _addressRepo.Insertar(direccion);
        if (idAddress < 0) { ShowError($"No se pudo crear la dirección. {ErrorConexion}"); return; }

        ent.IdAddress = idAddress;

        // 2. Crear entidad
        if (!_repo.Insertar(ent))
        {
            _addressRepo.Eliminar(idAddress); // rollback de la dirección
            ShowError($"No se pudo crear la entidad. {ErrorConexion}"); return;
        }

        CargarTabla(); Limpiar();
    }

    private void BtnModificar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná una entidad para modificar."); return; }
        if (!TryLeerFormulario(_seleccionado.IdEntity, out var ent, out var direccion)) return;

        ent.IdEntity = _seleccionado.IdEntity;
        ent.IdAddress = _seleccionado.IdAddress;

        // Actualizar dirección
        if (!_addressRepo.Actualizar(ent.IdAddress, direccion))
        { ShowError($"No se pudo actualizar la dirección. {ErrorConexion}"); return; }

        // Actualizar entidad
        if (!_repo.Actualizar(ent))
        { ShowError($"No se pudo modificar la entidad. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnEliminar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná una entidad para eliminar."); return; }

        if (MessageBox.Show($"¿Eliminar \"{_seleccionado.Name}\"?", "Confirmar",
            MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        var idAddress = _seleccionado.IdAddress;

        if (!_repo.Eliminar(_seleccionado.IdEntity))
        { ShowError($"No se pudo eliminar la entidad. {ErrorConexion}"); return; }

        // Intentar limpiar la dirección huérfana (best effort)
        _addressRepo.Eliminar(idAddress);

        CargarTabla(); Limpiar();
    }

    private void BtnLimpiar_Click(object sender, RoutedEventArgs e) => Limpiar();
    private void BtnVolver_Click(object sender, RoutedEventArgs e) { new MainWindow().Show(); Close(); }

    private bool TryLeerFormulario(int? excludeId, out Entity ent, out string direccion)
    {
        var idDimension = CmbDimension.SelectedValue as int?;
        var idZone = CmbZone.SelectedValue as int?;
        var idState = CmbState.SelectedValue as int?;

        var result = EntityValidator.Validate(
            TxtName.Text, TxtDescription.Text, TxtPhone.Text,
            TxtEmail.Text, TxtWww.Text, null,
            TxtAddress.Text,
            idDimension, idZone, idState);

        var errores = result.Errors;
        direccion = result.Direccion;

        ent = new Entity
        {
            Name = result.Nombre,
            Description = result.Descripcion,
            Phone = result.Telefono,
            Email = result.Email,
            Www = result.Www,
            Link = result.Link,
            IdDimension = result.IdDimension ?? 0,
            IdZone = result.IdZone ?? 0,
            IdState = result.IdState ?? 0,
        };

        if (errores.Count == 0)
        {
            var nombreRepetido = _repo.ExisteNombre(ent.Name, excludeId);
            if (nombreRepetido == null) { ShowError($"No se pudieron verificar los datos. {ErrorConexion}"); return false; }
            if (nombreRepetido == true) errores.Add($"Ya existe una entidad llamada \"{ent.Name}\".");
        }

        if (errores.Count > 0)
        {
            MessageBox.Show(string.Join(Environment.NewLine, errores), "Revisá los datos",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        return true;
    }

    private void Limpiar()
    {
        TxtName.Clear(); TxtDescription.Clear(); TxtAddress.Clear();
        TxtPhone.Clear(); TxtEmail.Clear(); TxtWww.Clear();
        CmbDimension.SelectedIndex = -1;
        CmbZone.SelectedIndex = -1;
        CmbState.SelectedIndex = -1;
        _seleccionado = null;
        TableEntity.SelectedItem = null;
    }

    private static void ShowAlert(string msg) => MessageBox.Show(msg, "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    private static void ShowError(string msg) => MessageBox.Show(msg, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
}
