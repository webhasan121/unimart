using Microsoft.AspNetCore.Mvc;

namespace Unimart.Controllers.Frontend;

public class InfoController : Controller
{
    [HttpGet("about")]
    public IActionResult About() => View("~/Views/Frontend/Info/About.cshtml");

    [HttpGet("contact")]
    public IActionResult Contact() => View("~/Views/Frontend/Info/Contact.cshtml");

    [HttpGet("faq")]
    public IActionResult Faq() => View("~/Views/Frontend/Info/Faq.cshtml");

    [HttpGet("privacy-policy")]
    public IActionResult PrivacyPolicy() => View("~/Views/Frontend/Info/PrivacyPolicy.cshtml");

    [HttpGet("terms")]
    public IActionResult Terms() => View("~/Views/Frontend/Info/Terms.cshtml");

    [HttpGet("return-policy")]
    public IActionResult ReturnPolicy() => View("~/Views/Frontend/Info/ReturnPolicy.cshtml");
}
