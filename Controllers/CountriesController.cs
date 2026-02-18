using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RestCountriesAPI.Services;
namespace RestCountriesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountriesController : ControllerBase
    {
        private readonly CountryService countryService;

        public CountriesController(CountryService countryService)
        {
            countryService = countryService;
        }

        [HttpGet("name/{name}")]
        public async Task<IActionResult> SearchCountries(string name)
        {
            var url = $"https://restcountries.com/v3.1/name/{name}";
            var res = await countryService.SearchCountries(url);

            if (res == null)
                return NotFound();

            return Ok(res);
        }
        [HttpGet("code/{code}")]
        public async Task<IActionResult> SearchCountriesByCode(string code)
        {
            var url = $"https://restcountries.com/v3.1/alpha/{code}";
            var res = await countryService.SearchCountries(url);
            if (res == null)
                return NotFound();
            return Ok(res);
        }
        [HttpGet("capital/{capital}")]
        public async Task<IActionResult> SearchCountriesByCapital(string capital)
        {
            var url = $"https://restcountries.com/v3.1/capital/{capital}";
            var res = await countryService.SearchCountries(url);
            if (res == null)
                return NotFound();
            return Ok(res);
        }
        [HttpGet("all")]
        public async Task<IActionResult> GetAllCountries([FromQuery] string fields)
        {
            var url = $"https://restcountries.com/v3.1/all?fields={fields}";
            var res = await countryService.SearchCountries(url);

            if (res == null)
                return NotFound();

            return Ok(res);
        }



    }
}
