using Microsoft.AspNetCore.Mvc;
using WebApplication.Models.Abstractions;   // IAgencyService
using WebApplication.Models.Domain;         // Agency

public class HomeController : Controller
{
    private readonly IAgencyService _agency;

    public HomeController(IAgencyService agency)
    {
        _agency = agency;
    }

    public IActionResult Index()
    {
        Agency model = _agency.GetAgency();   // גלוסעמ Company
        return View(model);
    }
}




