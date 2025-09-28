using Classwork21_PizzaStar_ASP.NET.Data;
using Classwork21_PizzaStar_ASP.NET.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;
using System.Net;
using Microsoft.EntityFrameworkCore;

namespace Classwork21_PizzaStar_ASP.NET.Controllers
{
    public class ContactController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new ContactFormViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Index(ContactFormViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var adminEmail = await _context.AdminSettings
                                           .Select(s => s.ContactEmail)
                                           .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(adminEmail))
            {
                ModelState.AddModelError("", "Email администратора не настроен.");
                return View(model);
            }

            try
            {
                using (var smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.Credentials = new NetworkCredential("ТВОЙ_EMAIL@gmail.com", "ПАРОЛЬ_ИЛИ_APP_PASSWORD");
                    smtp.EnableSsl = true;

                    var mail = new MailMessage
                    {
                        From = new MailAddress(model.Email),
                        Subject = "Сообщение с сайта PizzaStar",
                        Body = $"Имя: {model.Name}\nEmail: {model.Email}\nТелефон: {model.Phone}\n\nСообщение:\n{model.Message}"
                    };

                    mail.To.Add(adminEmail);

                    await smtp.SendMailAsync(mail);
                }

                ViewBag.Success = "Сообщение успешно отправлено!";
                ModelState.Clear();
                return View(new ContactFormViewModel());
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Ошибка отправки письма: {ex.Message}");
                return View(model);
            }
        }
    }
}
