namespace Ejemplo01_20253446;

public partial class NewPage1 : ContentPage
{
	public NewPage1()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
		(sender as Button).Text = "Presioname de nuevo";
    }
}