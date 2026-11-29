using RealEstate.Models;

namespace RealEstate.Web.ViewModels
{
    public class PropertyDetailsVM
    {
        public Property Property { get; set; } = new();

        public IEnumerable<Amenity> Amenities { get; set; } = new List<Amenity>();

        public ContactInfo? Contact { get; set; }
    }
}
