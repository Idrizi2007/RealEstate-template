using Microsoft.AspNetCore.Mvc;
using RealEstate.DataAccess.Repository.IRepository;
using RealEstate.Models;
using System.Diagnostics;
using RealEstate.Web.ViewModels;

namespace RealEstate.Web.Controllers;

[Area("Customer")]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IUnitOfWork _unitOfWork;
    public HomeController(ILogger<HomeController> logger, IUnitOfWork unitOfWork)
    {
        _logger = logger;
        _unitOfWork = unitOfWork;
    }

    public async Task<IActionResult> Index()
    {
        var properties = (await _unitOfWork.Properties.GetAllAsync(u => u.IsActive && u.City.IsActive, includeProperties: "PropertyType,Neighbourhood,City,Images")).OrderByDescending(p => p.CreatedAt).ToList();
        var cities = (await _unitOfWork.City.GetAllAsync(u => u.IsActive)).ToList();
        var propertyTypes = (await _unitOfWork.PropertyTypes.GetAllAsync()).ToList();
        var HomeVM = new HomeVM
        {
            Featured = properties.Take(3).ToList(),
            Latest = properties.Skip(3).Take(4).ToList(),
            Cities = cities,
            PropertyTypes = propertyTypes,
            CityCounts = properties.GroupBy(p => p.CityId ?? 0).ToDictionary(g => g.Key, g => g.Count())
        };
        return View(HomeVM);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
