using RealEstate.Models;

namespace RealEstate.Web.ViewModels
{
    public class PropertyFilterVM
    {
        public string? Listing { get; set; }

        public int? CityId { get; set; }

        public int? TypeId { get; set; }

        public decimal? MaxPrice { get; set; }

        public IEnumerable<City> Cities { get; set; } = new List<City>();

        public IEnumerable<PropertyType> PropertyTypes { get; set; } = new List<PropertyType>();

        public List<Property> Properties { get; set; } = new();
    }
}
