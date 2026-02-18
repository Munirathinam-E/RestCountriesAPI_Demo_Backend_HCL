using System.Text.Json;
using RestCountriesAPI.Models;
namespace RestCountriesAPI.Services
{
    public class CountryService
    {
        private HttpClient _httpClient;
        public CountryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Countries>> SearchCountries(string url)
        {
            var res = await _httpClient.GetAsync(url);

            if (!res.IsSuccessStatusCode)
                return null;

            var json = await res.Content.ReadAsStringAsync();

            var countries = JsonSerializer.Deserialize<List<Countries>>(json,
                           new JsonSerializerOptions
                             {
                                  PropertyNameCaseInsensitive = true
                             });

            return countries;
        }

    }
}

   


