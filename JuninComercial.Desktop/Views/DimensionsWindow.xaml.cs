using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using JuninComercial.Desktop.Data;
using JuninComercial.Desktop.Models;
using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Views;

public partial class DimensionsWindow : Window
{
    private const string ErrorConexion = "Verificá la conexión con la base de datos e intentá de nuevo.";

    private readonly ObservableCollection<Dimension> _data = new();
    private readonly DimensionRepository _repo = new();
    private Dimension? _seleccionado;

    public DimensionsWindow()
    {
        InitializeComponent();
        Table.ItemsSource = _data;
        CargarTabla();
    }

    private void CargarTabla()
    {
        _data.Clear();
        foreach (var d in _repo.ListarTodas()) _data.Add(d);
    }

    private void Table_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Table.SelectedItem is not Dimension d) return;
        _seleccionado = d;
        TxtName.Text = d.Name;
    }

    private void BtnCrear_Click(object sender, RoutedEventArgs e)
    {
        if (!TryValidar(null, out var nombre)) return;

        if (!_repo.Insertar(new Dimension { Name = nombre }))
        { ShowError($"No se pudo crear la dimensión. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnModificar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná una dimensión para modificar."); return; }
        if (!TryValidar(_seleccionado.IdDimension, out var nombre)) return;

        if (nombre == _seleccionado.Name) { ShowAlert("No hay cambios para guardar."); return; }

        if (!_repo.Actualizar(new Dimension { IdDimension = _seleccionado.IdDimension, Name = nombre }))
        { ShowError($"No se pudo modificar la dimensión. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnEliminar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná una dimensión para eliminar."); return; }

        var entidades = _repo.ContarEntidades(_seleccionado.IdDimension);
        if (entidades == null) { ShowError($"No se pudo verificar. {ErrorConexion}"); return; }
        if (entidades > 0) { ShowAlert($"No se puede eliminar \"{_seleccionado.Name}\": tiene {entidades} entidad(es) asociada(s)."); return; }

        if (MessageBox.Show($"¿Eliminar \"{_seleccionado.Name}\"?", "Confirmar",
            MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        if (!_repo.Eliminar(_seleccionado.IdDimension))
        { ShowError($"No se pudo eliminar la dimensión. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnLimpiar_Click(object sender, RoutedEventArgs e) => Limpiar();
    private void BtnVolver_Click(object sender, RoutedEventArgs e) { new MainWindow().Show(); Close(); }

    private bool TryValidar(int? excludeId, out string nombre)
    {
        var result = CatalogValidator.Validate(TxtName.Text);
        nombre = result.Nombre;
        var errores = result.Errors;

        if (errores.Count == 0)
        {
            var repetido = _repo.ExisteNombre(nombre, excludeId);
            if (repetido == null) { ShowError($"No se pudieron verificar los datos. {ErrorConexion}"); return false; }
            if (repetido == true) errores.Add($"Ya existe una dimensión llamada \"{nombre}\".");
        }

        if (errores.Count > 0)
        { MessageBox.Show(string.Join(Environment.NewLine, errores), "Revisá los datos", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

        return true;
    }

    private void Limpiar() { TxtName.Clear(); _seleccionado = null; Table.SelectedItem = null; }
    private static void ShowAlert(string msg) => MessageBox.Show(msg, "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    private static void ShowError(string msg) => MessageBox.Show(msg, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
}
