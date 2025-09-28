using Classwork21_PizzaStar_ASP.NET.Models;
using Classwork21_PizzaStar_ASP.NET.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;

namespace Classwork21_PizzaStar_ASP.NET.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public AccountController(UserManager<User> userManager, SignInManager<User> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [Route("login")]
        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [Route("login")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result =
                    await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false);
                if (result.Succeeded)
                {
                    // проверяем, принадлежит ли URL приложению
                    if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                    {
                        return Redirect(model.ReturnUrl);
                    }
                    else
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Неправильный логин и (или) пароль");
                }
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // удаляем аутентификационные куки
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        private readonly GoogleCaptchaConfig _captchaConfig;
        private readonly IHttpClientFactory _httpClientFactory;

        public AccountController(IOptions<GoogleCaptchaConfig> captchaConfig, IHttpClientFactory httpClientFactory)
        {
            _captchaConfig = captchaConfig.Value;
            _httpClientFactory = httpClientFactory;
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            var captcha = Request.Form["g-recaptcha-response"];
            if (string.IsNullOrEmpty(captcha))
            {
                ModelState.AddModelError("", "Пожалуйста, подтвердите что вы не робот.");
                return View(model);
            }

            var client = _httpClientFactory.CreateClient();
            var response = await client.GetFromJsonAsync<GoogleCaptchaResponse>(
                $"https://www.google.com/recaptcha/api/siteverify?secret={_captchaConfig.SecretKey}&response={captcha}");

            if (response == null || !response.Success)
            {
                ModelState.AddModelError("", "Ошибка проверки Google reCAPTCHA.");
                return View(model);
            }

            // ✅ если всё ок — выполняем регистрацию
            if (ModelState.IsValid)
            {
                // логика регистрации пользователя
            }

            return View(model);
        }
    }
}
