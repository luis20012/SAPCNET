using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using JuninComercial.Desktop.Data;
using JuninComercial.Desktop.Models;
using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Views;

public partial class EntrepreneursWindow : Window
{
    private const string ErrorConexion = "Verificá la conexión con la base de datos e intentá de nuevo.";

    private readonly ObservableCollection<Entrepreneur> _data = new();
    private readonly EntrepreneurRepository _repo = new();
    private Entrepreneur? _seleccionado;

    public EntrepreneursWindow()
    {
        InitializeComponent();
        Table.ItemsSource = _data;
        CmbCategory.ItemsSource = _repo.ListarCategorias();
        CargarTabla();
    }

    private void CargarTabla()
    {
        _data.Clear();
        foreach (var ent in _repo.ListarTodos()) _data.Add(ent);
    }

    private void Table_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Table.SelectedItem is not Entrepreneur ent) return;
        _seleccionado = ent;
        TxtName.Text = ent.Name;
        TxtSurname.Text = ent.Surname;
        TxtPhone.Text = ent.Phone ?? string.Empty;
        TxtEmail.Text = ent.Email ?? string.Empty;
        TxtInvestment.Text = ent.EstimatedInvestment?.ToString("F2", CultureInfo.InvariantCulture) ?? string.Empty;
        CmbCategory.SelectedValue = ent.IdCategory;
    }

    private void BtnCrear_Click(object sender, RoutedEventArgs e)
    {
        if (!TryValidar(null, out var ent)) return;

        if (!_repo.Insertar(ent))
        { ShowError($"No se pudo crear el emprendedor. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnModificar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná un emprendedor para modificar."); return; }
        if (!TryValidar(_seleccionado.IdEntrepreneur, out var ent)) return;

        ent.IdEntrepreneur = _seleccionado.IdEntrepreneur;

        if (!_repo.Actualizar(ent))
        { ShowError($"No se pudo modificar el emprendedor. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnEliminar_Click(object sender, RoutedEventArgs e)
    {
        if (_seleccionado == null) { ShowAlert("Seleccioná un emprendedor para eliminar."); return; }

        if (MessageBox.Show($"¿Eliminar \"{_seleccionado.NombreCompleto}\"?", "Confirmar",
            MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        if (!_repo.Eliminar(_seleccionado.IdEntrepreneur))
        { ShowError($"No se pudo eliminar el emprendedor. {ErrorConexion}"); return; }

        CargarTabla(); Limpiar();
    }

    private void BtnLimpiar_Click(object sender, RoutedEventArgs e) => Limpiar();
    private void BtnVolver_Click(object sender, RoutedEventArgs e) { new MainWindow().Show(); Close(); }

    private bool TryValidar(int? excludeId, out Entrepreneur ent)
    {
        ent = new Entrepreneur();
        var result = EntrepreneurValidator.Validate(TxtName.Text, TxtSurname.Text, TxtPhone.Text, TxtEmail.Text, TxtInvestment.Text);
        var errores = result.Errors;

        if (errores.Count == 0)
        {
            var repetido = _repo.ExisteNombreApellido(result.Nombre, result.Surname, excludeId);
            if (repetido == null) { ShowError($"No se pudieron verificar los datos. {ErrorConexion}"); return false; }
            if (repetido == true) errores.Add($"Ya existe un emprendedor \"{result.Surname}, {result.Nombre}\".");
        }

        if (errores.Count > 0)
        { MessageBox.Show(string.Join(Environment.NewLine, errores), "Revisá los datos", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

        ent.Name = result.Nombre;
        ent.Surname = result.Surname;
        ent.Phone = result.Phone;
        ent.Email = result.Email;
        ent.EstimatedInvestment = result.Investment;
        ent.IdCategory = CmbCategory.SelectedValue as int?;

        return true;
    }

    private void Limpiar()
    {
        TxtName.Clear(); TxtSurname.Clear(); TxtPhone.Clear();
        TxtEmail.Clear(); TxtInvestment.Clear();
        CmbCategory.SelectedIndex = -1;
        _seleccionado = null; Table.SelectedItem = null;
    }

    private static void ShowAlert(string msg) => MessageBox.Show(msg, "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    private static void ShowError(string msg) => MessageBox.Show(msg, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
}
