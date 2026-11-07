using System.Windows;
using JuninComercial.Desktop.Views;

namespace JuninComercial.Desktop;

/// <summary>
/// Equivalente a org.junincomercial.PrimaryController.
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void MenuPaises_Click(object sender, RoutedEventArgs e)
    {
        // Sin Owner: en WPF, cerrar la ventana dueña cierra también las ventanas que posee,
        // y acá se cierra MainWindow justo después de abrir Países.
        var countriesWindow = new CountriesWindow();
        countriesWindow.Show();
        Close();
    }

    private void MenuProvincias_Click(object sender, RoutedEventArgs e)
    {
        var provincesWindow = new ProvincesWindow();
        provincesWindow.Show();
        Close();
    }

    private void MenuDepartamentos_Click(object sender, RoutedEventArgs e)
    {
        // Sin Owner: en WPF, cerrar la ventana dueña cierra también las ventanas que posee.
        var departmentsWindow = new DepartmentsWindow();
        departmentsWindow.Show();
        Close();
    }

    private void MenuDistritos_Click(object sender, RoutedEventArgs e)
    {
        var districtsWindow = new DistrictsWindow();
        districtsWindow.Show();
        Close();
    }

    private void MenuEntidades_Click(object sender, RoutedEventArgs e)
    {
        new EntitiesWindow().Show(); Close();
    }

    private void MenuZonas_Click(object sender, RoutedEventArgs e)
    {
        new ZonesWindow().Show(); Close();
    }

    private void MenuEstados_Click(object sender, RoutedEventArgs e)
    {
        new StatesWindow().Show(); Close();
    }

    private void MenuDimensiones_Click(object sender, RoutedEventArgs e)
    {
        new DimensionsWindow().Show(); Close();
    }

    private void MenuCategorias_Click(object sender, RoutedEventArgs e)
    {
        new CategoriesWindow().Show(); Close();
    }

    private void MenuProveedores_Click(object sender, RoutedEventArgs e)
    {
        new SuppliersWindow().Show(); Close();
    }

    private void MenuPropietarios_Click(object sender, RoutedEventArgs e)
    {
        new OwnersWindow().Show(); Close();
    }

    private void MenuCalificaciones_Click(object sender, RoutedEventArgs e)
    {
        new QualificationsWindow().Show(); Close();
    }

    private void MenuTiposEntidad_Click(object sender, RoutedEventArgs e)
    {
        new TypeEntitiesWindow().Show(); Close();
    }

    private void MenuEstablecimientos_Click(object sender, RoutedEventArgs e)
    {
        new EstablishmentsWindow().Show(); Close();
    }

    private void MenuEmprendedores_Click(object sender, RoutedEventArgs e)
    {
        new EntrepreneursWindow().Show(); Close();
    }

    private void MenuComentarios_Click(object sender, RoutedEventArgs e)
    {
        new CommentsWindow().Show(); Close();
    }

    private void MenuUsuarios_Click(object sender, RoutedEventArgs e)
    {
        new UsersWindow().Show(); Close();
    }

    private void MenuLogins_Click(object sender, RoutedEventArgs e)
    {
        new LoginsWindow().Show(); Close();
    }

    private void MenuPerfiles_Click(object sender, RoutedEventArgs e)
    {
        new ProfilesWindow().Show(); Close();
    }

    private void MenuUserProfiles_Click(object sender, RoutedEventArgs e)
    {
        new UserProfilesWindow().Show(); Close();
    }

    private void MenuAcercaDe_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(
            "JuninComercial - Directorio Inteligente\n" +
            "Versión 1.0\n\n" +
            "Aplicación de administración del directorio comercial.\n" +
            "Desarrollado con WPF (.NET 10) y MySQL.",
            "Acerca de", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void MenuCerrar_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
