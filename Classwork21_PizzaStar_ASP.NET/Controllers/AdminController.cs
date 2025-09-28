using Classwork21_PizzaStar_ASP.NET.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Classwork21_PizzaStar_ASP.NET.Controllers
{
    [HttpGet]
    public async Task<IActionResult> Settings()
    {
        var settings = await _context.AdminSettings.FirstOrDefaultAsync();
        if (settings == null) settings = new AdminSettings();
        return View(settings);
    }

    [HttpPost]
    public async Task<IActionResult> Settings(AdminSettings model)
    {
        if (!ModelState.IsValid) return View(model);

        var settings = await _context.AdminSettings.FirstOrDefaultAsync();
        if (settings == null)
        {
            _context.AdminSettings.Add(model);
        }
        else
        {
            settings.ContactEmail = model.ContactEmail;
            _context.AdminSettings.Update(settings);
        }

        await _context.SaveChangesAsync();
        ViewBag.Success = "Email администратора обновлён!";
        return View(model);
    }

}
