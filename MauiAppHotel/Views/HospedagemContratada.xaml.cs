namespace MauiAppHotel.Views;

public partial class HospedagemContratada : ContentPage
{
	public HospedagemContratada()
	{
		InitializeComponent();
	}
	private void Button_clicked(object sender,EventArgs e)
	{
		try
		{
			Navigation.PushAsync(new ContratacaoHospedagem());
		}
		catch(Exception ex)
		{
			DisplayAlert("erro", ex.Message, "ok");
		}


	}

    private void Button_Clicked_Sobre(object sender, EventArgs e)
    {
		try
		{
			Navigation.PushAsync(new Sobre());
		}catch (Exception ex)
		{
			DisplayAlert("erro", ex.Message, "ok");
		}

    }
}