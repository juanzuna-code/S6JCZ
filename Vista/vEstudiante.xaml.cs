using Newtonsoft.Json;
using S6JCZ.Modelos;
using System.Collections.ObjectModel;

namespace S6JCZ.Vista;

public partial class vEstudiante : ContentPage
{
	private const string URL = "http://192.168.101.53/ws_estudiante/ws.php?";
	private readonly HttpClient client = new HttpClient();
	private ObservableCollection<Estudiante> _estud =new ObservableCollection<Estudiante> ();

	public async void get()
	{
		var content = await client.GetStringAsync(URL);
		List<Estudiante> objEstudiante = JsonConvert.DeserializeObject<List<Estudiante>>(content);
		_estud = new ObservableCollection<Estudiante>(objEstudiante);
        listaEstudiantes.ItemsSource = _estud;
    }
    public vEstudiante()
	{
		InitializeComponent();
		listaEstudiantes.ItemsSource = _estud;
        get();
    }

    private void btnAgregar_Clicked(object sender, EventArgs e)
    {
		Navigation.PushAsync(new vAgregarEstudiante());
    }

    private void listaEstudiantes_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
		var objEstudiante = (Estudiante)e.SelectedItem;
		Navigation.PushAsync(new vActEli(objEstudiante));
    }
}