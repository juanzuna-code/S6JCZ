using S6JCZ.Modelos;
using System.Net;

namespace S6JCZ.Vista;

public partial class vActEli : ContentPage
{
	public vActEli(Estudiante datos)
	{
		InitializeComponent();
        txtCodigo.Text = datos.codigo.ToString();
        txtNombre.Text = datos.nombre.ToString();
        txtApellido.Text = datos.apellido.ToString();  
        txtEdad.Text = datos.edad.ToString();
    }

    private async void btnActualizar_Clicked(object sender, EventArgs e)
    {
        try
        {
            WebClient client = new WebClient();
            string url = $"http://192.168.101.53/ws_estudiante/ws.php?codigo={txtCodigo.Text}&nombre={txtNombre.Text}&apellido={txtApellido.Text}&edad={txtEdad.Text}";
            var parametros = new System.Collections.Specialized.NameValueCollection();
            client.UploadValues(url, "PUT", parametros);
            await DisplayAlertAsync("Alerta", "Estudiante actualizado correctamente", "Cerrar");
            await Navigation.PushAsync(new vEstudiante());
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "Cerrar");
        }
    }

    private async void btnEliminar_Clicked(object sender, EventArgs e)
    {
        try
        {
            WebClient client = new WebClient();
            string url = $"http://192.168.101.53/ws_estudiante/ws.php?codigo={txtCodigo.Text}";
            var parametros = new System.Collections.Specialized.NameValueCollection();
            client.UploadValues(url, "DELETE", parametros);
            await DisplayAlertAsync("Alerta", "Estudiante eliminado correctamente", "Cerrar");
            await Navigation.PushAsync(new vEstudiante());
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "Cerrar");
        }
    }
}