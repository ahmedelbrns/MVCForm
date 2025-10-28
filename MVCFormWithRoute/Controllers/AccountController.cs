using Demo.DAL.Models;
using Demo.PL.Helpers;
using Demo.PL.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Demo.PL.Controllers
{
    public class AccountController : Controller
    {
        //Register
        //Login/Logout
        //forget password
        //reset password

        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public AccountController(UserManager<AppUser> userManager,SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }
        //register
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel registerVM)
        {
            if (!ModelState.IsValid)
            {
                return View(registerVM);
            }
            AppUser user = new AppUser()
            {
                UserName = registerVM.Email.Split("@")[0],
                Email = registerVM.Email,
                FirstName = registerVM.FName,
                LastName = registerVM.LName,
                IsAgree = registerVM.IsAgree,
            };
            var result = await _userManager.CreateAsync(user, registerVM.Password);
            if (result.Succeeded)
            {
                //await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Login");
            }
            foreach (var item in result.Errors)
            {
                ModelState.AddModelError(string.Empty, item.Description);
            }
            return View(registerVM);
        }
        //Login
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginVM)
        {// simple way
            if (!ModelState.IsValid)
                return View(loginVM);

            var user = await _userManager.FindByEmailAsync(loginVM.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Email does not exist");
                return View(loginVM);
            }

            var result = await _signInManager.PasswordSignInAsync(user, loginVM.Password, loginVM.RememberMe, false);
            if (result.Succeeded)
                return RedirectToAction("Index", "Home");

            ModelState.AddModelError(string.Empty, "Incorrect password");
            return View(loginVM);
        }

        /*
                    if (ModelState.IsValid)
                    {
                        var user = await _userManager.FindByEmailAsync(loginVM.Email);
                        if (user != null)
                        {
                            var flag = await _userManager.CheckPasswordAsync(user, loginVM.Password);
                            if (flag)
                            {
                                //login
                                var result = await _signInManager.PasswordSignInAsync(user, loginVM.Password, loginVM.RememberMe, false);
                                if (result.Succeeded)
                                {
                                    return RedirectToAction("Index", "Home");
                                }
                            }
                            else
                            {
                                ModelState.AddModelError(string.Empty, "Incorrect password");
                            }
                        }
                        else
                        {
                            //email no exist
                            ModelState.AddModelError(string.Empty, "Email is not exist");
                        }
                    }
                    return View(loginVM);



         */

        //Logout
        public new async Task<IActionResult> SignOut()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        //ForgetPassword
        [HttpGet]
        public IActionResult ForgetPassword()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SendResetPasswordEmail(ForgetPasswordViewModel forgetPasswordVM)
        {
            if (!ModelState.IsValid)
            {
                return View("ForgetPassword", forgetPasswordVM);
            }
            var user = await _userManager.FindByEmailAsync(forgetPasswordVM.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Email does not exist");
                return View("ForgetPassword", forgetPasswordVM);
            }
            //generate token
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            // Valid For Only One Time For This User
            //https://localhost:7257/Account/ResetPassword?email=ahmed@gmail.com?Token=jdkaskdjhajkd
            var resetLink = Url.Action("ResetPassword", "Account", new { email = forgetPasswordVM.Email, token = token }, Request.Scheme);
            //send email
            Email email = new Email()
            {
                To = forgetPasswordVM.Email,
                Subject = "Reset Password",
                Body = resetLink
            };
            //send email logic here (e.g., using an email service)
            EmailSettings.SendEmail(email);
            return RedirectToAction(nameof(CheckYourInbox));
        }
        public IActionResult CheckYourInbox()
        {
            return View();
        }
        // Reset Password
        public IActionResult ResetPassword(string email, string token)
        {
            var model = new ResetPasswordViewModel
            {
                Email = email,
                Token = token
            };
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "User not found");
                return View(model);
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if (result.Succeeded)
                return RedirectToAction(nameof(Login));

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }


        // Reset Password
        //public IActionResult ResetPassword(string email, string token)
        //{
        //    TempData["email"] = email;
        //    TempData["token"] = token;

        //    return View();
        //}

        //[HttpPost]
        //public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        string email = TempData["email"] as string;
        //        string token = TempData["token"] as string;
        //        var User = await _userManager.FindByEmailAsync(email);
        //        var Result = await _userManager.ResetPasswordAsync(User, token, model.NewPassword);
        //        if (Result.Succeeded)
        //            return RedirectToAction(nameof(Login));
        //        else
        //            foreach (var error in Result.Errors)
        //                ModelState.AddModelError(string.Empty, error.Description);
        //    }
        //    return View(model);
        //}


    }// AccountController
}
