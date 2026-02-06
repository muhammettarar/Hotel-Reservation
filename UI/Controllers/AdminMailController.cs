using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Mvc;
using MimeKit;

using UI.Models.Mail;

namespace UI.Controllers
{
    public class AdminMailController : Controller
    {


        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(AdminMailViewModel model)
        {
            MimeMessage mimeMessage = new MimeMessage();
            //Kimden
            MailboxAddress mailboxAddress = new MailboxAddress("HotelierAdmin", "qayrix@gmail.com");
            mimeMessage.From.Add(mailboxAddress);

            //Kime
            MailboxAddress mailboxAddressTo = new MailboxAddress("User", model.ReceiverMail);
            mimeMessage.To.Add(mailboxAddressTo);

            //Mesaj içeriği
            var bodyBuilder = new BodyBuilder();
            bodyBuilder.TextBody = model.Body;
            mimeMessage.Body = bodyBuilder.ToMessageBody();

            mimeMessage.Subject = model.Subject;

            SmtpClient client = new SmtpClient();
            client.Connect("smtp.gmail.com", 587, false);
            client.Authenticate("qayrix@gmail.com", "gaev zedg oezr yfmj");
            client.Send(mimeMessage);
            client.Disconnect(true);
            return View();
        }
    }
}