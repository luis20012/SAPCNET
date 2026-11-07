using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using JuninComercial.Desktop.Data;
using JuninComercial.Desktop.Models;
using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Views;

/// <summary>
/// ABM de distritos. Formulario arriba, botones Crear/Modificar/Eliminar/Limpiar y tabla abajo.
/// El departamento se elige de un desplegable.
/// </summary>
public partial class DistrictsWindow : Window
{
    private const string ErrorConexion = "Verificá la conexión con la base de datos e intentá de nuevo.";

    private readonly ObservableCollection<District> _data = new();
    private readonly DistrictRepository _repo = new();

    private District? _seleccionado;

    public DistrictsWindow()
    {
        InitializeComponent();
        TableDistrict.ItemsSource = _data;
        CargarDepartamentos();
        CargarTabla();
    }

    private void CargarDepartamentos()
    {
        var departamentos = _repo.ListarDepartamentos();
        CmbDepartment.ItemsSource = departamentos;

        if (departamentos.Count == 0)
        {
            ShowAlert("No hay departamentos cargados (o no se pudo conectar a la base). " +
                      "Sin departamentos no se pueden crear distritos.");
        }
    }

    private void CargarTabla()
    {
        _data.Clear();
        foreach (var d in _repo.ListarTodos())
        {
            _data.Add(d);
        }
    }

    private void TableDistrict_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (TableDistrict.SelectedItem is not District d)
            return;

        _seleccionado = d;
        TxtName.Text = d.Name;
        CmbDepartment.SelectedValue = d.IdDepartment;
    }

    private void BtnCrear_Click(object sender, RoutedEventArgs e)
    {
        if (!TryLeerFormulario(excludeId: null, out var datos))
            return;

        if (!_repo.Insertar(datos))
        {
            ShowError($"No se pudo crear el distrito. {ErrorConexion}");
            return;
        }

        CargarTabla();
        Limpiar();
    }

    private void BtnModificar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null)
        {
            ShowAlert("Seleccioná un distrito para modificar.");
            return;
        }

        if (!TryLeerFormulario(_seleccionado.IdDistrict, out var datos))
            return;

        if (datos.Name == _seleccionado.Name && datos.IdDepartment == _seleccionado.IdDepartment)
        {
            ShowAlert("No hay cambios para guardar.");
            return;
        }

        datos.IdDistrict = _seleccionado.IdDistrict;

        if (!_repo.Actualizar(datos))
        {
            ShowError($"No se pudo modificar el distrito. {ErrorConexion}");
            return;
        }

        CargarTabla();
        Limpiar();
    }

    private void BtnEliminar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null)
        {
            ShowAlert("Seleccioná un distrito para eliminar.");
            return;
        }

        var result = MessageBox.Show($"¿Eliminar \"{_seleccionado.Name}\"?", "Confirmar",
            MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
            return;

        if (!_repo.Eliminar(_seleccionado.IdDistrict))
        {
            ShowError($"No se pudo eliminar el distrito. {ErrorConexion}");
            return;
        }

        CargarTabla();
        Limpiar();
    }

    private void BtnLimpiar_Click(object sender, RoutedEventArgs e)
    {
        Limpiar();
    }

    private void BtnVolver_Click(object sender, RoutedEventArgs e)
    {
        var main = new MainWindow();
        main.Show();
        Close();
    }

    /// <summary>
    /// Valida formato y, si es correcto, las reglas que requieren la base:
    /// nombre único dentro del departamento y departamento existente.
    /// </summary>
    private bool TryLeerFormulario(int? excludeId, out District datos)
    {
        var idDepartment = CmbDepartment.SelectedValue as int?;
        var result = DistrictValidator.Validate(TxtName.Text, idDepartment);
        var errores = result.Errors;

        datos = new District
        {
            Name = result.Nombre,
            IdDepartment = result.IdDepartment,
        };

        if (errores.Count == 0)
        {
            var depExiste = _repo.ExisteDepartamento(datos.IdDepartment!.Value);
            var nombreRepetido = _repo.ExisteNombreEnDepartamento(datos.Name, datos.IdDepartment, excludeId);

            if (depExiste == null || nombreRepetido == null)
            {
                ShowError($"No se pudieron verificar los datos. {ErrorConexion}");
                return false;
            }

            if (depExiste == false)
                errores.Add("El departamento seleccionado ya no existe. Volvé a abrir la ventana.");

            if (nombreRepetido == true)
                errores.Add($"Ya existe un distrito llamado \"{datos.Name}\" en ese departamento.");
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
        TxtName.Clear();
        CmbDepartment.SelectedIndex = -1;
        _seleccionado = null;
        TableDistrict.SelectedItem = null;
    }

    private static void ShowAlert(string msg)
    {
        MessageBox.Show(msg, "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    private static void ShowError(string msg)
    {
        MessageBox.Show(msg, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
