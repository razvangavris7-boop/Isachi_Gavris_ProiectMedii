namespace Isachi_Gavris_TicketingMobile
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Inregistram ruta pentru pagina de detalii
            Routing.RegisterRoute(nameof(TicketDetailPage), typeof(TicketDetailPage));
        }
    }
}