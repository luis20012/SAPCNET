using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using JuninComercial.Desktop.Data;
using JuninComercial.Desktop.Models;
using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Views;

public partial class CategoriesWindow : Window
{
    private const string ErrorConexion = "Verificá la conexión con la base de datos e intentá de nuevo.";

    private readonly ObservableCollection<Category> _data = new();
    private readonly CategoryRepository _repo = new();
    private Category? _seleccionado;

    public CategoriesWindow()
    {
        InitializeComponent();
        Table.ItemsSource = _data;
        CargarTabla();
    }

    private void CargarTabla()
    {
        _data.Clear();
        foreach (var c in _repo.ListarTodas()) _data.Add(c);
    }

    private void Table_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Table.SelectedItem is not Category c) return;
        _seleccionado = c;
        TxtName.Text = c.Name;
        TxtType.Text = c.Type;
    }

    private void BtnCrear_Click(object sender, RoutedEventArgs e)
    {
        if (!TryValidar(null, out var nombre, out var tipo)) return;

        if (!_repo.Insertar(new Category { Name = nombre, Type = tipo }))
        { ShowError($"No se pudo crear la categoría. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnModificar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná una categoría para modificar."); return; }
        if (!TryValidar(_seleccionado.IdCategory, out var nombre, out var tipo)) return;

        if (nombre == _seleccionado.Name && tipo == _seleccionado.Type)
        { ShowAlert("No hay cambios para guardar."); return; }

        if (!_repo.Actualizar(new Category { IdCategory = _seleccionado.IdCategory, Name = nombre, Type = tipo }))
        { ShowError($"No se pudo modificar la categoría. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnEliminar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná una categoría para eliminar."); return; }

        var entidades = _repo.ContarEntidades(_seleccionado.IdCategory);
        if (entidades == null) { ShowError($"No se pudo verificar. {ErrorConexion}"); return; }
        if (entidades > 0) { ShowAlert($"No se puede eliminar \"{_seleccionado.Name}\": tiene {entidades} entidad(es) asociada(s)."); return; }

        if (MessageBox.Show($"¿Eliminar \"{_seleccionado.Name}\"?", "Confirmar",
            MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        if (!_repo.Eliminar(_seleccionado.IdCategory))
        { ShowError($"No se pudo eliminar la categoría. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnLimpiar_Click(object sender, RoutedEventArgs e) => Limpiar();
    private void BtnVolver_Click(object sender, RoutedEventArgs e) { new MainWindow().Show(); Close(); }

    private bool TryValidar(int? excludeId, out string nombre, out string tipo)
    {
        var result = CategoryValidator.Validate(TxtName.Text, TxtType.Text);
        nombre = result.Nombre;
        tipo = result.Tipo;
        var errores = result.Errors;

        if (errores.Count == 0)
        {
            var repetido = _repo.ExisteNombre(nombre, excludeId);
            if (repetido == null) { ShowError($"No se pudieron verificar los datos. {ErrorConexion}"); return false; }
            if (repetido == true) errores.Add($"Ya existe una categoría llamada \"{nombre}\".");
        }

        if (errores.Count > 0)
        { MessageBox.Show(string.Join(Environment.NewLine, errores), "Revisá los datos", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

        return true;
    }

    private void Limpiar() { TxtName.Clear(); TxtType.Clear(); _seleccionado = null; Table.SelectedItem = null; }
    private static void ShowAlert(string msg) => MessageBox.Show(msg, "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    private static void ShowError(string msg) => MessageBox.Show(msg, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
}
