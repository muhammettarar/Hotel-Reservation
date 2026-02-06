using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using UI.Dtos.BookingDto;
using UI.Dtos.ContactDto;
using UI.Dtos.MessageCategoryDto;
using UI.Models.Staff;
using static System.Net.Mime.MediaTypeNames;

namespace UI.Controllers
{
    [AllowAnonymous]
    public class ContactController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ContactController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient(); //Bir tane istemci oluştur
            var responseMessage = await client.GetAsync("https://localhost:5001/api/MessageCategory");
            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<ResultMessageCategoryDto>>(jsonData);

            List<SelectListItem> values2 = values.Select(x => new SelectListItem
            {
                Text = x.MessageCategoryName,
                Value = x.MessageCategoryId.ToString()
            }).ToList();
                                   
            ViewBag.sli = values2;
            TempData["sa"] = "56";
            return View();
        }
        [HttpGet]
        public PartialViewResult SendMessage()
        {
            TempData["sa"] = "56";
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(CreateContactDto createContactDto)
        {
            createContactDto.Date = DateTime.Parse(DateTime.Now.ToShortDateString());
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createContactDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            await client.PostAsync("https://localhost:5001/api/Contact", stringContent);
            return RedirectToAction("Index", "Default");
        }
    }
}
