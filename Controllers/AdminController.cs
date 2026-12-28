using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace security_and_authentication.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    public IActionResult Dashboard()
    {
        return View();
    }
}
