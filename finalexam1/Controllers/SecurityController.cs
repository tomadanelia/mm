using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

public class SecurityController : Controller
{
    public IActionResult Login()
    {
        return View();
    }

    static Dictionary<String, String> users = new Dictionary<String, String>
    {
        {
        "Mike","1234"},
        { 
        "Michael","12345"
        }

    };

    [HttpPost]
    public IActionResult Login(String UID, String PWD)
    {
        if (users.ContainsKey(UID) && users[UID]==PWD)
        {
            var claims = new List<Claim> { new Claim(ClaimTypes.Name, UID) };
            var claimIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimIdentity)).Wait();
            return RedirectToAction("Index", "Home");
        }
        else
        {
            ViewBag.Msg = "Incorrect UserName or Password";
            return Login();
        }
    }
    [HttpPost]
    public IActionResult Logout()
    {
      HttpContext.SignOutAsync().Wait();
        return RedirectToAction("Login");
    }
}