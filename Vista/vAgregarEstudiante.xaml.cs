using System.Net;

namespace S6JCZ.Vista;

public partial class vAgregarEstudiante : ContentPage
{
	public vAgregarEstudiante()
	{
		InitializeComponent();
	}

    private async void Button_Clicked(object sender, EventArgs e)
    {
		try
		{
            WebClient client = new WebClient();
            var parametros = new System.Collections.Specialized.NameValueCollection();
            parametros.Add("nombre", txtNombre.Text);
            parametros.Add("apellido", txtApellido.Text);
            parametros.Add("edad", txtEdad.Text);
            client.UploadValues("http://192.168.101.53/ws_estudiante/ws.php", "POST", parametros); 
            await DisplayAlertAsync("Alerta", "Estudiante agregado correctamente", "Cerrar");
            Navigation.PushAsync(new vEstudiante());
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync ("Error", ex.Message, "Cerar");
        }
    }
}