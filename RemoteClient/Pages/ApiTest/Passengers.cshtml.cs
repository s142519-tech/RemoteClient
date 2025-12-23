using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;


namespace RemoteClient.Pages.ApiTest
{
    public class PassengersModel : PageModel
    {
        private readonly IHttpClientFactory _factory;

        public List<PassengerDto> Passengers { get; set; } = new();

        public PassengersModel(IHttpClientFactory factory)
        {
            _factory = factory;
        }

        public async Task OnGetAsync()
        {
            var client = _factory.CreateClient("Api");
            Passengers = await client.GetFromJsonAsync<List<PassengerDto>>("api/passenger")
                         ?? new();
        }
    }
    public class PassengerDto
    {
        public int PassengerId { get; set; }
        public string Name { get; set; }
    }
}
