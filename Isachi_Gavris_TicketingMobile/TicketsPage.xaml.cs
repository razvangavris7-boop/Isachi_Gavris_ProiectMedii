using Isachi_Gavris_TicketingMobile.Models;
using Isachi_Gavris_TicketingMobile.Services;


namespace Isachi_Gavris_TicketingMobile
{
    public partial class TicketsPage : ContentPage
    {
        RestService _service;
        List<Ticket> _allTickets = new List<Ticket>(); // Lista completa pentru cautare

        public TicketsPage()
        {
            InitializeComponent();
            _service = new RestService();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadData();
        }

        async Task LoadData()
        {
            // Descarcam toate tichetele
            _allTickets = await _service.GetTicketsAsync();

            // Le afisam in lista
            listView.ItemsSource = _allTickets;
        }

        private async void refreshView_Refreshing(object sender, EventArgs e)
        {
            await LoadData();
            refreshView.IsRefreshing = false;
        }

        void OnSearchBarTextChanged(object sender, TextChangedEventArgs e)
        {
            var searchTerm = e.NewTextValue;

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                listView.ItemsSource = _allTickets;
            }
            else
            {
                listView.ItemsSource = _allTickets
                    .Where(t => t.Description != null &&
                                t.Description.ToLower().Contains(searchTerm.ToLower()))
                    .ToList();
            }
        }

        async void OnAddTicketClicked(object sender, EventArgs e)
        {
            var navigationParameter = new Dictionary<string, object>
            {
                { "SelectedTicket", new Ticket { CreatedDate = DateTime.Now } }
            };
            await Shell.Current.GoToAsync(nameof(TicketDetailPage), navigationParameter);
        }

        async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Ticket selectedTicket)
            {
                var navigationParameter = new Dictionary<string, object>
                {
                    { "SelectedTicket", selectedTicket }
                };
                await Shell.Current.GoToAsync(nameof(TicketDetailPage), navigationParameter);
                listView.SelectedItem = null;
            }
        }
    }
}