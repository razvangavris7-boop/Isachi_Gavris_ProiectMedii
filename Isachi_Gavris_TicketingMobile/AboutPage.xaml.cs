namespace Isachi_Gavris_TicketingMobile
{
    public partial class AboutPage : ContentPage
    {
        public AboutPage()
        {
            InitializeComponent();
        }

        private async void OnWebsiteClicked(object sender, EventArgs e)
        {
            // Deschide browserul cu site-ul facultatii 
            try
            {
                await Launcher.Default.OpenAsync("https://https://econ.ubbcluj.ro/");
            }
            catch (Exception)
            {
                await DisplayAlert("Eroare", "Nu am putut deschide link-ul.", "OK");
            }
        }
    }
}