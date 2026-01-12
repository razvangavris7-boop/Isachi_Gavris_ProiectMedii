using System.Text;
using System.Text.Json;
using Isachi_Gavris_TicketingMobile.Models;

namespace Isachi_Gavris_TicketingMobile.Services
{
    public class RestService
    {
        HttpClient _client;
        JsonSerializerOptions _serializerOptions;

        
        string BaseUrl = "https://localhost:7145/api";

        public RestService()
        {
            HttpClientHandler handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;

            _client = new HttpClient(handler);
            _serializerOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };
        }

        
        public async Task<List<Ticket>> GetTicketsAsync()
        {
            List<Ticket> items = new List<Ticket>();
            try
            {
                HttpResponseMessage response = await _client.GetAsync($"{BaseUrl}/Tickets");
                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    items = JsonSerializer.Deserialize<List<Ticket>>(content, _serializerOptions);
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
            return items;
        }

        public async Task SaveTicketAsync(Ticket item, bool isNewItem = false)
        {
            try
            {
                string json = JsonSerializer.Serialize<Ticket>(item, _serializerOptions);
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                if (isNewItem)
                    await _client.PostAsync($"{BaseUrl}/Tickets", content);
                else
                    await _client.PutAsync($"{BaseUrl}/Tickets/{item.ID}", content);
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
        }

        public async Task DeleteTicketAsync(Ticket item)
        {
            try { await _client.DeleteAsync($"{BaseUrl}/Tickets/{item.ID}"); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
        }

        
        public async Task<List<Category>> GetCategoriesAsync()
        {
            List<Category> items = new List<Category>();
            try
            {
                HttpResponseMessage response = await _client.GetAsync($"{BaseUrl}/Categories"); 
                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    items = JsonSerializer.Deserialize<List<Category>>(content, _serializerOptions);
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
            return items;
        }

        
        public async Task<List<Technician>> GetTechniciansAsync()
        {
            List<Technician> items = new List<Technician>();
            try
            {
                HttpResponseMessage response = await _client.GetAsync($"{BaseUrl}/Technicians"); 
                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    items = JsonSerializer.Deserialize<List<Technician>>(content, _serializerOptions);
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
            return items;
        }
        public async Task SaveCategoryAsync(Category item)
        {
            try
            {
                string json = JsonSerializer.Serialize<Category>(item, _serializerOptions);
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                // Daca are ID 0 e noua (POST), altfel e update (PUT) - aici facem doar POST simplificat
                await _client.PostAsync($"{BaseUrl}/Categories", content);
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
        }

        public async Task DeleteCategoryAsync(Category item)
        {
            try
            {
                await _client.DeleteAsync($"{BaseUrl}/Categories/{item.ID}");
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
        }
    }
}