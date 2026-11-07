using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using JuninComercial.Desktop.Data;
using JuninComercial.Desktop.Models;
using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Views;

public partial class TypeEntitiesWindow : Window
{
    private const string ErrorConexion = "Verificá la conexión con la base de datos e intentá de nuevo.";

    private readonly ObservableCollection<TypeEntity> _data = new();
    private readonly TypeEntityRepository _repo = new();
    private TypeEntity? _seleccionado;

    public TypeEntitiesWindow()
    {
        InitializeComponent();
        Table.ItemsSource = _data;
        CargarTabla();
    }

    private void CargarTabla()
    {
        _data.Clear();
        foreach (var t in _repo.ListarTodos()) _data.Add(t);
    }

    private void Table_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Table.SelectedItem is not TypeEntity t) return;
        _seleccionado = t;
        TxtName.Text = t.Name;
    }

    private void BtnCrear_Click(object sender, RoutedEventArgs e)
    {
        if (!TryValidar(null, out var nombre)) return;

        if (!_repo.Insertar(new TypeEntity { Name = nombre }))
        { ShowError($"No se pudo crear el tipo de entidad. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnModificar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná un tipo de entidad para modificar."); return; }
        if (!TryValidar(_seleccionado.IdTypeEntity, out var nombre)) return;

        if (nombre == _seleccionado.Name) { ShowAlert("No hay cambios para guardar."); return; }

        if (!_repo.Actualizar(new TypeEntity { IdTypeEntity = _seleccionado.IdTypeEntity, Name = nombre }))
        { ShowError($"No se pudo modificar el tipo de entidad. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnEliminar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná un tipo de entidad para eliminar."); return; }

        if (MessageBox.Show($"¿Eliminar \"{_seleccionado.Name}\"?", "Confirmar",
            MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        if (!_repo.Eliminar(_seleccionado.IdTypeEntity))
        { ShowError($"No se pudo eliminar el tipo de entidad. {ErrorConexion}"); return; }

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
            if (repetido == true) errores.Add($"Ya existe un tipo de entidad llamado \"{nombre}\".");
        }

        if (errores.Count > 0)
        { MessageBox.Show(string.Join(Environment.NewLine, errores), "Revisá los datos", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

        return true;
    }

    private void Limpiar() { TxtName.Clear(); _seleccionado = null; Table.SelectedItem = null; }
    private static void ShowAlert(string msg) => MessageBox.Show(msg, "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    private static void ShowError(string msg) => MessageBox.Show(msg, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
}
