using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using JuninComercial.Desktop.Data;
using JuninComercial.Desktop.Models;
using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Views;

/// <summary>
/// ABM de provincias. Formulario arriba, botones Crear/Modificar/Eliminar/Limpiar y tabla abajo.
/// El país se elige de un desplegable (muestra el nombre, guarda el id_country).
/// </summary>
public partial class ProvincesWindow : Window
{
    private const string ErrorConexion = "Verificá la conexión con la base de datos e intentá de nuevo.";

    private readonly ObservableCollection<Province> _data = new();
    private readonly ProvinceRepository _repo = new();
    private readonly CountryRepository _countryRepo = new();

    private Province? _seleccionado;

    public ProvincesWindow()
    {
        InitializeComponent();
        TableProvince.ItemsSource = _data;
        CargarPaises();
        CargarTabla();
    }

    private void CargarPaises()
    {
        var paises = _countryRepo.ListarTodas();
        CmbCountry.ItemsSource = paises;

        if (paises.Count == 0)
        {
            ShowAlert("No hay países cargados (o no se pudo conectar a la base). " +
                      "Sin países no se pueden crear provincias.");
        }
    }

    private void CargarTabla()
    {
        _data.Clear();
        foreach (var p in _repo.ListarTodas())
        {
            _data.Add(p);
        }
    }

    private void TableProvince_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (TableProvince.SelectedItem is not Province p)
            return;

        _seleccionado = p;
        TxtName.Text = p.Name;
        CmbCountry.SelectedValue = p.IdCountry;
    }

    private void BtnCrear_Click(object sender, RoutedEventArgs e)
    {
        if (!TryLeerFormulario(excludeId: null, out var datos))
            return;

        if (!_repo.Insertar(datos))
        {
            ShowError($"No se pudo crear la provincia. {ErrorConexion}");
            return;
        }

        CargarTabla();
        Limpiar();
    }

    private void BtnModificar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null)
        {
            ShowAlert("Seleccioná una provincia para modificar.");
            return;
        }

        if (!TryLeerFormulario(_seleccionado.IdProvince, out var datos))
            return;

        if (datos.Name == _seleccionado.Name && datos.IdCountry == _seleccionado.IdCountry)
        {
            ShowAlert("No hay cambios para guardar.");
            return;
        }

        datos.IdProvince = _seleccionado.IdProvince;

        if (!_repo.Actualizar(datos))
        {
            ShowError($"No se pudo modificar la provincia. {ErrorConexion}");
            return;
        }

        CargarTabla();
        Limpiar();
    }

    private void BtnEliminar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null)
        {
            ShowAlert("Seleccioná una provincia para eliminar.");
            return;
        }

        var departamentos = _repo.ContarDepartamentos(_seleccionado.IdProvince);
        if (departamentos == null)
        {
            ShowError($"No se pudo verificar si la provincia tiene departamentos. {ErrorConexion}");
            return;
        }

        if (departamentos > 0)
        {
            ShowAlert($"No se puede eliminar \"{_seleccionado.Name}\": tiene {departamentos} departamento(s) asociado(s).");
            return;
        }

        var result = MessageBox.Show($"¿Eliminar \"{_seleccionado.Name}\"?", "Confirmar",
            MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
            return;

        if (!_repo.Eliminar(_seleccionado.IdProvince))
        {
            ShowError($"No se pudo eliminar la provincia. {ErrorConexion}");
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
    /// nombre único dentro del país y país existente.
    /// </summary>
    private bool TryLeerFormulario(int? excludeId, out Province datos)
    {
        var idCountry = CmbCountry.SelectedValue as int?;
        var result = ProvinceValidator.Validate(TxtName.Text, idCountry);
        var errores = result.Errors;

        datos = new Province
        {
            Name = result.Nombre,
            IdCountry = result.IdCountry,
        };

        if (errores.Count == 0)
        {
            var paisExiste = _repo.ExistePais(datos.IdCountry!.Value);
            var nombreRepetido = _repo.ExisteNombreEnPais(datos.Name, datos.IdCountry, excludeId);

            if (paisExiste == null || nombreRepetido == null)
            {
                ShowError($"No se pudieron verificar los datos. {ErrorConexion}");
                return false;
            }

            if (paisExiste == false)
                errores.Add("El país seleccionado ya no existe. Volvé a abrir la ventana.");

            if (nombreRepetido == true)
                errores.Add($"Ya existe una provincia llamada \"{datos.Name}\" en ese país.");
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
        CmbCountry.SelectedIndex = -1;
        _seleccionado = null;
        TableProvince.SelectedItem = null;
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
