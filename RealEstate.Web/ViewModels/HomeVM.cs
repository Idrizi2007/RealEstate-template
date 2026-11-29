using RealEstate.Models;

namespace RealEstate.Web.ViewModels
{
    public class HomeVM
    {
        public List<Property> Featured { get; set; } = new();

        public List<Property> Latest { get; set; } = new();

        public IEnumerable<City> Cities { get; set; } = new List<City>();

        public IEnumerable<PropertyType> PropertyTypes { get; set; } = new List<PropertyType>();

        public Dictionary<int, int> CityCounts { get; set; } = new();
    }
}
