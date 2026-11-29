using Microsoft.AspNetCore.Mvc;
using RealEstate.DataAccess.Repository.IRepository;
using RealEstate.Web.ViewModels;
namespace RealEstate.Web.Areas.Customer
{
    [Area("Customer")]
    public class PropertyController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public PropertyController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IActionResult> Index()
        {
            var propetiesFromDb = (await _unitOfWork.Properties.GetAllAsync(u => u.IsActive! && u.City.IsActive, includeProperties: "PropertyType,Neighbourhood,City,Images")).OrderByDescending(u => u.CreatedAt);
            return View(propetiesFromDb);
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
