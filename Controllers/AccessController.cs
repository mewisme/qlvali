
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using QLVali.Models;

namespace QLVali.Controllers;

public class AccessController : Controller
{
    private readonly ILogger<AccessController> _logger;
    private readonly QlbanVaLiContext _dbContext;
    private readonly IWebHostEnvironment _env;
    private readonly IConfiguration _configuration;
    public AccessController(ILogger<AccessController> logger, QlbanVaLiContext dcContext, IWebHostEnvironment env, IConfiguration configuration) {
        _logger = logger;
        _dbContext = dcContext;
        _env = env;
        _configuration = configuration;
    }
    
    [HttpGet]
    public IActionResult Login() {
        if(HttpContext.Session.GetString("UserName") == null) {
            return View();
        } else {
            return RedirectToAction("Index", "Home");
        } 
    }

    [HttpPost]
    public IActionResult Login(TUser user) {
        if (user == null || string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.Password)) {
            ModelState.AddModelError(string.Empty, "Username and password are required.");
            return View(user);
        }

        if (HttpContext.Session.GetString("UserName") != null) {
            return RedirectToAction("Index", "Home");
        }

        var u = _dbContext.TUsers.Where(item => item.Username.Equals(user.Username) &&
            item.Password.Equals(user.Password)).FirstOrDefault();
        

        if (u != null) {
            HttpContext.Session.SetString("UserName", u.Username.ToString());
            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, "Invalid username or password.");
        return View(user);
    }

    public IActionResult Logout() {
        HttpContext.Session.Clear();
        HttpContext.Session.Remove("UserName");
        return RedirectToAction("Login", "Access");
    }
}