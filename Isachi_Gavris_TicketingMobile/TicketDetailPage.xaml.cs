using Isachi_Gavris_TicketingMobile.Models;
using Isachi_Gavris_TicketingMobile.Services;

namespace Isachi_Gavris_TicketingMobile
{
    [QueryProperty(nameof(TicketToEdit), "SelectedTicket")]
    public partial class TicketDetailPage : ContentPage
    {
        RestService _service;
        Ticket _ticket;
        bool _isNew = true;

        public Ticket TicketToEdit
        {
            set
            {
                _ticket = value;
                OnPropertyChanged();
                if (_ticket != null)
                {
                    _isNew = false;
                    BindingContext = _ticket;
                }
            }
        }

        public TicketDetailPage()
        {
            InitializeComponent();
            _service = new RestService();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            var categories = await _service.GetCategoriesAsync();
            pickerCategory.ItemsSource = categories;

            var technicians = await _service.GetTechniciansAsync();
            pickerTechnician.ItemsSource = technicians;

            if (!_isNew && _ticket != null)
            {
                // Corectie: Verificam ID-ul in loc de obiect
                if (_ticket.CategoryID != null)
                    pickerCategory.SelectedItem = categories.FirstOrDefault(c => c.ID == _ticket.CategoryID);

                if (_ticket.TechnicianID != null)
                    pickerTechnician.SelectedItem = technicians.FirstOrDefault(t => t.ID == _ticket.TechnicianID);
            }
        }

        async void OnSaveButtonClicked(object sender, EventArgs e)
        {
            var tempTicket = (Ticket)BindingContext;
            if (string.IsNullOrWhiteSpace(tempTicket.Description))
            {
                await DisplayAlert("Eroare", "Descrierea este obligatorie!", "OK");
                return;
            }

            if (_isNew)
            {
                _ticket = tempTicket;
            }
            // Fix critic: Daca ID-ul e 0, fortam sa fie tratat ca nou
            if (_ticket.ID == 0) _isNew = true;

            var selectedCategory = pickerCategory.SelectedItem as Category;
            var selectedTechnician = pickerTechnician.SelectedItem as Technician;

            if (selectedCategory != null)
            {
                _ticket.CategoryID = selectedCategory.ID;
                _ticket.Category = null;
            }

            if (selectedTechnician != null)
            {
                _ticket.TechnicianID = selectedTechnician.ID;
                _ticket.Technician = null;
            }

            _ticket.EquipmentID = null;
            // AM STERS LINIA _ticket.Equipment = null PENTRU CA NU EXISTA IN MODEL

            await _service.SaveTicketAsync(_ticket, _isNew);
            await Shell.Current.GoToAsync("..");
        }

        async void OnDeleteButtonClicked(object sender, EventArgs e)
        {
            if (!_isNew)
            {
                await _service.DeleteTicketAsync(_ticket);
            }
            await Shell.Current.GoToAsync("..");
        }
    }
}