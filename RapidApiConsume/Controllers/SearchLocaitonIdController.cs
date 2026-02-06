using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Newtonsoft.Json;
using RapidApiConsume.Models;
using System.Collections.Generic;
using System.Linq;

namespace RapidApiConsume.Controllers
{
    public class SearchLocaitonIdController : Controller
    {
        public async Task<IActionResult> Index(string cityName="manisa")
        {

            List<BookingApiLocationSearchViewModel> apiMoiveViewModels = new List<BookingApiLocationSearchViewModel>();
            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri($"https://booking-com.p.rapidapi.com/v1/hotels/locations?name={cityName}&locale=en-gb"),
                Headers =
    {
        { "x-rapidapi-key", "c9fd894fdcmsh41a2e59eb43c25dp10074djsnaf065067b1d5" },
        { "x-rapidapi-host", "booking-com.p.rapidapi.com" },
    },
            };
            using (var response = await client.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
                var body = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<BookingApiLocationSearchViewModel>>(body);
                return View(values.Take(1));
            }
        }
    }
}