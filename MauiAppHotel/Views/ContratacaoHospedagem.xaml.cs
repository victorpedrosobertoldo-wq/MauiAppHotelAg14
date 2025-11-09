namespace MauiAppHotel.Views;

public partial class ContratacaoHospedagem : ContentPage
{
	App PropriedadesApp;
	public ContratacaoHospedagem()
	{
		InitializeComponent();
	
		PropriedadesApp = (App)Application.Current;
		pck_quarto.ItemsSource = PropriedadesApp.lista_Quarto;
    
		dtpck_check_in.MinimumDate = DateTime.Now;
		dtpck_check_in.MaximumDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month + 1, DateTime.Now.Day);
    
		dtpck_check_out.MinimumDate = dtpck_check_in.Date.HasValue 
			? dtpck_check_in.Date.Value.AddDays(1) 
			: DateTime.Now.AddDays(1);
        dtpck_check_out.MaximumDate = dtpck_check_in.Date.HasValue 
            ? dtpck_check_in.Date.Value.AddMonths(6) 
            : DateTime.Now.AddMonths(6);
    }
	private void OnButtonClicked(object sender, EventArgs e)
	{
		try
		{
			Navigation.PushAsync(new HospedagemContratada());
        }
        catch (Exception ex)
		{
			DisplayAlert("Erro", ex.Message, "OK");
        }
    }

    private void dtpck_check_in_DateSelected(object sender, DateChangedEventArgs e)
    {
		DatePicker elemento = sender as DatePicker;

        DateTime data_selecionada_checkin = (DateTime)elemento.Date;

		dtpck_check_out.MinimumDate = data_selecionada_checkin.AddDays(1);
		dtpck_check_out.MaximumDate = data_selecionada_checkin.AddMonths(6);

    }
}