using Isachi_Gavris_TicketingMobile.Models;
using Isachi_Gavris_TicketingMobile.Services;

namespace Isachi_Gavris_TicketingMobile
{
    public partial class CategoriesPage : ContentPage
    {
        RestService _service;

        public CategoriesPage()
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
            var categories = await _service.GetCategoriesAsync();
            listView.ItemsSource = categories;
        }

        private async void refreshView_Refreshing(object sender, EventArgs e)
        {
            await LoadData();
            refreshView.IsRefreshing = false;
        }

        // Adaugare
        async void OnAddCategoryClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(entryCategoryName.Text))
            {
                await DisplayAlert("Eroare", "Scrie un nume!", "OK");
                return;
            }

            var newCat = new Category { Name = entryCategoryName.Text };
            await _service.SaveCategoryAsync(newCat);

            entryCategoryName.Text = string.Empty; // Golim casuta
            await LoadData(); // Reincarcam lista
        }

        // Stergere
        async void OnDeleteCategoryClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var category = button.CommandParameter as Category;

            bool confirm = await DisplayAlert("Stergere", $"Stergi categoria '{category.Name}'?", "Da", "Nu");
            if (confirm)
            {
                await _service.DeleteCategoryAsync(category);
                await LoadData();
            }
        }
    }
}