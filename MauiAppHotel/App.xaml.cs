using Microsoft.Extensions.DependencyInjection;
using MauiAppHotel.Models;
namespace MauiAppHotel
{
    public partial class App : Application
    {
        public List<Quarto> lista_Quarto = new List<Quarto>
        {
            new Quarto { Descricao = "Suite Super luxo", ValorDiariaAdulto = 110.0, ValorDiariaCrianca = 55.0 },
            new Quarto { Descricao = "Suite Luxo", ValorDiariaAdulto = 80.0, ValorDiariaCrianca = 40.0 },
            new Quarto { Descricao = "Suite Single", ValorDiariaAdulto = 50.0, ValorDiariaCrianca = 25.0 },
            new Quarto { Descricao = "Suite crise", ValorDiariaAdulto = 25.0, ValorDiariaCrianca = 12.5 }
        };

        public App()
        {
            InitializeComponent();
        
            MainPage = new NavigationPage(new Views.ContratacaoHospedagem());
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = base.CreateWindow(activationState);
            
              window.Width = 400;   
              window.Height = 600;

            return window;
        }
    }
}