using HotelProject.EntityLayer.Concrete;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using UI.Dtos.BookingDto;
using UI.Dtos.ServiceDto;

namespace UI.Controllers
{
    public class BookingAdminController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public BookingAdminController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient(); //Bir tane istemci oluştur
            var responseMessage = await client.GetAsync("https://localhost:5001/api/BookingAPI");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultBookingDto>>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ApprovedReservation(ApprovedReservationDto approvedReservationDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // veya başka bir HTTP cevabı döndürebilirsiniz
            }

            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(approvedReservationDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PutAsync("https://localhost:5001/api/BookingAPI/BookingStatus", stringContent);

            if (responseMessage.IsSuccessStatusCode)
            {
                return Ok(new { message = "Booking approved successfully." });
            }
            else
            {
                return BadRequest(new { error = "An error occurred while processing your request." });
            }
        }

    }
}