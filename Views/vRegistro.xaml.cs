using System.Globalization;

namespace atupizaS2B.Views;

public partial class vRegistro : ContentPage
{
	public vRegistro()
	{
		InitializeComponent();
	}

    //  private void btnImprimir_Clicked(object sender, EventArgs e)
    //  {
    //string nombre = txtNombre.Text;
    //string carrera = pkCarrera.Items[pkCarrera.SelectedIndex].ToString();
    //DisplayAlertAsync("MENSAJE DE ALERTA", 
    //	"Bienvenido " + nombre + " tu carrera es " + carrera, "Cerrar");
    //  }

    private async void btnImprimir_Clicked(object sender, EventArgs e)
    {
        //texto
        string nombre = txtNombre.Text;
        //DatePicker


        var fecha = Convert.ToDateTime(dpNacimiento.Date);
        string fNac = fecha.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);


        //Picker
        if (string.IsNullOrWhiteSpace(nombre))
        {
            await DisplayAlertAsync("MENSAJE DE ALERTA", "Ingrese su nombre.", "Cerrar");
            return;
        }


        if (pkCarrera.SelectedIndex == -1)
        {
            await DisplayAlertAsync("MENSAJE DE ALERTA", "Elija una carrera.", "Cerrar");
            return;
        }

       
        string carrera = pkCarrera.Items[pkCarrera.SelectedIndex];

           await DisplayAlertAsync("MENSAJE DE ALERTA",
            "Bienvenido " + nombre + " tu carrera es " + carrera + "\n Naciste en " + fNac, 
            "Cerrar");

       

    }
}