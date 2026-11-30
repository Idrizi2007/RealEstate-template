using Microsoft.AspNetCore.Mvc;
using RealEstate.DataAccess.Repository.IRepository;
using RealEstate.Web.ViewModels;
namespace RealEstate.Web.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class PropertyController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public PropertyController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IActionResult> Index(string? listing, int? cityId, int? typeId, decimal? maxPrice)
        {
            var propetiesFromDb = (await _unitOfWork.Properties.GetAllAsync(u => u.IsActive! && u.City.IsActive && (cityId == null || u.CityId == cityId) 
                                    && (typeId == null || u.PropertyTypeId == typeId)  
                                    && (listing != "shitje" || u.SalePrice.HasValue) 
                                    && (listing != "qira" || u.RentPrice.HasValue) 
                                    && (maxPrice == null || listing != "shitje" || u.SalePrice <= maxPrice) 
                                    && (maxPrice == null || listing != "qira" || u.RentPrice <= maxPrice) 
                                   
                                    , includeProperties: "PropertyType,Neighbourhood,City,Images")).OrderByDescending(u => u.CreatedAt);
            var propertyfilterVM = new PropertyFilterVM()
            {
                Listing = listing,
                CityId = cityId,
                TypeId = typeId,
                MaxPrice = maxPrice,
                Cities = await _unitOfWork.City.GetAllAsync(u => u.IsActive!),
                PropertyTypes = await _unitOfWork.PropertyTypes.GetAllAsync(),
                Properties = propetiesFromDb.ToList()

            };
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_Results", propertyfilterVM);
            }
            return View(propertyfilterVM);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {   
        
            var propertyFromDb = await _unitOfWork.Properties.GetAsync(u => u.Id == id && u.IsActive! && u.City.IsActive, includeProperties: "PropertyType,Neighbourhood,City,Images"); 
           
            if (propertyFromDb == null)
            {
                return NotFound();
            }

            var amenitiesFromDb = (await _unitOfWork.PropertyAmenities.GetAllAsync(u => u.PropertyId == id, includeProperties: "Amenity")).Select(u => u.Amenity!);
            var contactsFromDb = await _unitOfWork.ContactInfo.GetAsync();

            var propertyDetailsViewModel = new PropertyDetailsVM()
            {
                Property = propertyFromDb,
                Amenities = amenitiesFromDb.ToList(),
                Contact = contactsFromDb
            };
            return View(propertyDetailsViewModel);
        }
    }
}
