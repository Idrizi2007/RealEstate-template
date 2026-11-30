using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RealEstate.Models;

namespace RealEstate.DataAccess
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<City> Cities { get; set; }
        public DbSet<PropertyType> PropertyTypes { get; set; }
        public DbSet<Amenity> Amenities { get; set; }
        public DbSet<Neighbourhood> Neighbourhoods { get; set; }
        public DbSet<ContactInfo> ContactInfos { get; set; }
        public DbSet<Property> Properties { get; set; }
        public DbSet<PropertyImage> PropertyImages { get; set; }
        public DbSet<PropertyAmenity> PropertyAmenities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelbuilder)
        {
            base.OnModelCreating(modelbuilder);

            modelbuilder.Entity<Neighbourhood>().HasOne(n => n.City)
                                                .WithMany()
                                                .HasForeignKey(n => n.CityId)
                                                .OnDelete(DeleteBehavior.Restrict);
            modelbuilder.Entity<Property>().HasOne(p => p.PropertyType)
                                           .WithMany()
                                           .HasForeignKey(p => p.PropertyTypeId)
                                           .OnDelete(DeleteBehavior.Restrict);

            modelbuilder.Entity<Property>().HasOne(p => p.City)
                                           .WithMany()
                                           .HasForeignKey(p => p.CityId)
                                           .OnDelete(DeleteBehavior.Restrict);

            modelbuilder.Entity<Property>().HasOne(p => p.Neighbourhood)
                                           .WithMany()
                                           .HasForeignKey(p => p.NeighbourhoodId)
                                           .OnDelete(DeleteBehavior.Restrict);

            modelbuilder.Entity<Property>().HasIndex(p => p.ReferenceCode).IsUnique();

            modelbuilder.Entity<PropertyAmenity>().HasKey(pa => new { pa.PropertyId, pa.AmenityId });

            modelbuilder.Entity<City>().HasData(
                new City { Id = 101, Name = "Tiranë", IsActive = true },
                new City { Id = 102, Name = "Durrës", IsActive = true },
                new City { Id = 103, Name = "Vlorë", IsActive = true });

            modelbuilder.Entity<Neighbourhood>().HasData(
                new Neighbourhood { Id = 101, Name = "Blloku", CityId = 101, IsActive = true },
                new Neighbourhood { Id = 102, Name = "Komuna e Parisit", CityId = 101, IsActive = true },
                new Neighbourhood { Id = 103, Name = "Ali Demi", CityId = 101, IsActive = true },
                new Neighbourhood { Id = 104, Name = "Shëtitorja", CityId = 102, IsActive = true },
                new Neighbourhood { Id = 105, Name = "Plazh", CityId = 102, IsActive = true },
                new Neighbourhood { Id = 106, Name = "Lungomare", CityId = 103, IsActive = true },
                new Neighbourhood { Id = 107, Name = "Uji i Ftohtë", CityId = 103, IsActive = true });

            modelbuilder.Entity<PropertyType>().HasData(
                new PropertyType { Id = 101, Name = "Apartament" },
                new PropertyType { Id = 102, Name = "Vilë" },
                new PropertyType { Id = 103, Name = "Dyqan" },
                new PropertyType { Id = 104, Name = "Zyrë" });

            modelbuilder.Entity<Amenity>().HasData(
                new Amenity { Id = 101, Name = "Ashensor", IconClass = "fa-solid fa-elevator" },
                new Amenity { Id = 102, Name = "Parkim", IconClass = "bi bi-p-square" },
                new Amenity { Id = 103, Name = "Wi-Fi", IconClass = "bi bi-wifi" },
                new Amenity { Id = 104, Name = "Kondicioner", IconClass = "bi bi-snow" },
                new Amenity { Id = 105, Name = "Pamje nga deti", IconClass = "bi bi-water" },
                new Amenity { Id = 106, Name = "E mobiluar", IconClass = "fa-solid fa-couch" },
                new Amenity { Id = 107, Name = "Kopsht", IconClass = "bi bi-tree" },
                new Amenity { Id = 108, Name = "Siguri 24 orë", IconClass = "bi bi-shield-check" });

            modelbuilder.Entity<Property>().HasData(
                new Property
                {
                    Id = 101, ReferenceCode = "AP-101", Title = "Apartament 2+1 në Bllok",
                    PropertyTypeId = 101, CityId = 101, NeighbourhoodId = 101,
                    SalePrice = 245000, AreaM2 = 96, Bedrooms = 2, Bathrooms = 2, Floor = 5, TotalFloors = 9, YearBuilt = 2019,
                    Description = "<p>Apartament me shumë dritë në zemër të Bllokut, me dy dhoma gjumi, dy banjo dhe ballkon.</p>",
                    IsActive = true, CreatedAt = new DateTime(2026, 11, 28, 0, 0, 0, DateTimeKind.Utc)
                },
                new Property
                {
                    Id = 102, ReferenceCode = "AP-102", Title = "Apartament 1+1 me pamje nga deti",
                    PropertyTypeId = 101, CityId = 102, NeighbourhoodId = 104,
                    SalePrice = 98000, RentPrice = 450, Deposit = 450, MinimumTermMonths = 12,
                    AreaM2 = 62, Bedrooms = 1, Bathrooms = 1, Floor = 6, TotalFloors = 8, YearBuilt = 2021,
                    Description = "<p>Apartament 1+1 pranë shëtitores, me ballkon nga deti. Ofrohet për shitje ose me qira.</p>",
                    IsActive = true, CreatedAt = new DateTime(2026, 11, 27, 0, 0, 0, DateTimeKind.Utc)
                },
                new Property
                {
                    Id = 103, ReferenceCode = "VL-103", Title = "Vilë me kopsht në Uji i Ftohtë",
                    PropertyTypeId = 102, CityId = 103, NeighbourhoodId = 107,
                    SalePrice = 420000, AreaM2 = 240, Bedrooms = 4, Bathrooms = 3, TotalFloors = 3, YearBuilt = 2017,
                    Description = "<p>Vilë tre kate me kopsht, parkim dhe pamje të hapur nga gjiri.</p>",
                    IsActive = true, CreatedAt = new DateTime(2026, 11, 26, 0, 0, 0, DateTimeKind.Utc)
                },
                new Property
                {
                    Id = 104, ReferenceCode = "AP-104", Title = "Apartament 2+1 me qira në Komunën e Parisit",
                    PropertyTypeId = 101, CityId = 101, NeighbourhoodId = 102,
                    RentPrice = 650, Deposit = 650, MinimumTermMonths = 12,
                    AreaM2 = 88, Bedrooms = 2, Bathrooms = 1, Floor = 3, TotalFloors = 7, YearBuilt = 2015,
                    Description = "<p>Apartament i mobiluar, gati për banim, pranë shkollave dhe transportit.</p>",
                    IsActive = true, CreatedAt = new DateTime(2026, 11, 25, 0, 0, 0, DateTimeKind.Utc)
                },
                new Property
                {
                    Id = 105, ReferenceCode = "DQ-105", Title = "Dyqan pranë shëtitores",
                    PropertyTypeId = 103, CityId = 102, NeighbourhoodId = 104,
                    RentPrice = 900, Deposit = 1800, MinimumTermMonths = 24,
                    AreaM2 = 74, Bathrooms = 1, Floor = 0, TotalFloors = 6, YearBuilt = 2018,
                    Description = "<p>Ambient tregtar me vitrinë të gjerë në një rrugë me shumë kalimtarë.</p>",
                    IsActive = true, CreatedAt = new DateTime(2026, 11, 24, 0, 0, 0, DateTimeKind.Utc)
                },
                new Property
                {
                    Id = 106, ReferenceCode = "ZY-106", Title = "Zyrë moderne në Bllok",
                    PropertyTypeId = 104, CityId = 101, NeighbourhoodId = 101,
                    RentPrice = 1400, Deposit = 2800, MinimumTermMonths = 24,
                    AreaM2 = 130, Bathrooms = 2, Floor = 4, TotalFloors = 10, YearBuilt = 2022,
                    Description = "<p>Zyrë e hapur me dy salla takimesh, ashensor dhe siguri 24 orë.</p>",
                    IsActive = true, CreatedAt = new DateTime(2026, 11, 23, 0, 0, 0, DateTimeKind.Utc)
                },
                new Property
                {
                    Id = 107, ReferenceCode = "AP-107", Title = "Apartament 3+1 në Ali Demi",
                    PropertyTypeId = 101, CityId = 101, NeighbourhoodId = 103,
                    SalePrice = 168000, AreaM2 = 118, Bedrooms = 3, Bathrooms = 2, Floor = 2, TotalFloors = 6, YearBuilt = 2012,
                    Description = "<p>Apartament familjar me tre dhoma gjumi, kuzhinë të veçantë dhe dy ballkone.</p>",
                    IsActive = true, CreatedAt = new DateTime(2026, 11, 22, 0, 0, 0, DateTimeKind.Utc)
                },
                new Property
                {
                    Id = 108, ReferenceCode = "AP-108", Title = "Garsoniere pranë plazhit",
                    PropertyTypeId = 101, CityId = 102, NeighbourhoodId = 105,
                    RentPrice = 280, Deposit = 280, MinimumTermMonths = 6,
                    AreaM2 = 38, Bedrooms = 1, Bathrooms = 1, Floor = 1, TotalFloors = 5, YearBuilt = 2010,
                    Description = "<p>Garsoniere e vogël dhe praktike, pak minuta nga plazhi.</p>",
                    IsActive = true, CreatedAt = new DateTime(2026, 11, 21, 0, 0, 0, DateTimeKind.Utc)
                },
                new Property
                {
                    Id = 109, ReferenceCode = "VL-109", Title = "Vilë dykatëshe në Lungomare",
                    PropertyTypeId = 102, CityId = 103, NeighbourhoodId = 106,
                    SalePrice = 560000, AreaM2 = 280, Bedrooms = 5, Bathrooms = 4, TotalFloors = 2, YearBuilt = 2020,
                    Description = "<p>Vilë pranë detit, me tarracë të madhe dhe parkim privat. Aktualisht jo në treg.</p>",
                    IsActive = false, CreatedAt = new DateTime(2026, 11, 20, 0, 0, 0, DateTimeKind.Utc)
                });

            modelbuilder.Entity<PropertyAmenity>().HasData(
                new PropertyAmenity { PropertyId = 101, AmenityId = 101 },
                new PropertyAmenity { PropertyId = 101, AmenityId = 102 },
                new PropertyAmenity { PropertyId = 101, AmenityId = 104 },
                new PropertyAmenity { PropertyId = 102, AmenityId = 101 },
                new PropertyAmenity { PropertyId = 102, AmenityId = 105 },
                new PropertyAmenity { PropertyId = 102, AmenityId = 106 },
                new PropertyAmenity { PropertyId = 103, AmenityId = 102 },
                new PropertyAmenity { PropertyId = 103, AmenityId = 105 },
                new PropertyAmenity { PropertyId = 103, AmenityId = 107 },
                new PropertyAmenity { PropertyId = 104, AmenityId = 103 },
                new PropertyAmenity { PropertyId = 104, AmenityId = 104 },
                new PropertyAmenity { PropertyId = 104, AmenityId = 106 },
                new PropertyAmenity { PropertyId = 105, AmenityId = 104 },
                new PropertyAmenity { PropertyId = 106, AmenityId = 101 },
                new PropertyAmenity { PropertyId = 106, AmenityId = 103 },
                new PropertyAmenity { PropertyId = 106, AmenityId = 108 },
                new PropertyAmenity { PropertyId = 107, AmenityId = 101 },
                new PropertyAmenity { PropertyId = 107, AmenityId = 102 },
                new PropertyAmenity { PropertyId = 108, AmenityId = 106 },
                new PropertyAmenity { PropertyId = 109, AmenityId = 102 },
                new PropertyAmenity { PropertyId = 109, AmenityId = 105 },
                new PropertyAmenity { PropertyId = 109, AmenityId = 107 });

            modelbuilder.Entity<PropertyImage>().HasData(
                new PropertyImage { Id = 101, PropertyId = 101, ImageUrl = "/images/seed/101-1.svg", AltText = "Pamje nga jashtë", IsPrimary = true, SortOrder = 0 },
                new PropertyImage { Id = 102, PropertyId = 101, ImageUrl = "/images/seed/101-2.svg", AltText = "Dhoma e ndenjes", IsPrimary = false, SortOrder = 1 },
                new PropertyImage { Id = 103, PropertyId = 101, ImageUrl = "/images/seed/101-3.svg", AltText = "Kuzhina", IsPrimary = false, SortOrder = 2 },
                new PropertyImage { Id = 104, PropertyId = 102, ImageUrl = "/images/seed/102-1.svg", AltText = "Pamje nga jashtë", IsPrimary = true, SortOrder = 0 },
                new PropertyImage { Id = 105, PropertyId = 102, ImageUrl = "/images/seed/102-2.svg", AltText = "Dhoma e ndenjes", IsPrimary = false, SortOrder = 1 },
                new PropertyImage { Id = 106, PropertyId = 102, ImageUrl = "/images/seed/102-3.svg", AltText = "Dhoma e gjumit", IsPrimary = false, SortOrder = 2 },
                new PropertyImage { Id = 107, PropertyId = 103, ImageUrl = "/images/seed/103-1.svg", AltText = "Pamje nga jashtë", IsPrimary = true, SortOrder = 0 },
                new PropertyImage { Id = 108, PropertyId = 103, ImageUrl = "/images/seed/103-2.svg", AltText = "Dhoma e ndenjes", IsPrimary = false, SortOrder = 1 },
                new PropertyImage { Id = 109, PropertyId = 103, ImageUrl = "/images/seed/103-3.svg", AltText = "Dhoma e gjumit", IsPrimary = false, SortOrder = 2 },
                new PropertyImage { Id = 110, PropertyId = 104, ImageUrl = "/images/seed/104-1.svg", AltText = "Pamje nga jashtë", IsPrimary = true, SortOrder = 0 },
                new PropertyImage { Id = 111, PropertyId = 104, ImageUrl = "/images/seed/104-2.svg", AltText = "Dhoma e ndenjes", IsPrimary = false, SortOrder = 1 },
                new PropertyImage { Id = 112, PropertyId = 104, ImageUrl = "/images/seed/104-3.svg", AltText = "Kuzhina", IsPrimary = false, SortOrder = 2 },
                new PropertyImage { Id = 113, PropertyId = 105, ImageUrl = "/images/seed/105-1.svg", AltText = "Pamje nga jashtë", IsPrimary = true, SortOrder = 0 },
                new PropertyImage { Id = 114, PropertyId = 105, ImageUrl = "/images/seed/105-2.svg", AltText = "Brenda dyqanit", IsPrimary = false, SortOrder = 1 },
                new PropertyImage { Id = 115, PropertyId = 106, ImageUrl = "/images/seed/106-1.svg", AltText = "Pamje nga jashtë", IsPrimary = true, SortOrder = 0 },
                new PropertyImage { Id = 116, PropertyId = 106, ImageUrl = "/images/seed/106-2.svg", AltText = "Brenda zyrës", IsPrimary = false, SortOrder = 1 },
                new PropertyImage { Id = 117, PropertyId = 107, ImageUrl = "/images/seed/107-1.svg", AltText = "Pamje nga jashtë", IsPrimary = true, SortOrder = 0 },
                new PropertyImage { Id = 118, PropertyId = 107, ImageUrl = "/images/seed/107-2.svg", AltText = "Dhoma e ndenjes", IsPrimary = false, SortOrder = 1 },
                new PropertyImage { Id = 119, PropertyId = 107, ImageUrl = "/images/seed/107-3.svg", AltText = "Dhoma e gjumit", IsPrimary = false, SortOrder = 2 },
                new PropertyImage { Id = 120, PropertyId = 108, ImageUrl = "/images/seed/108-1.svg", AltText = "Pamje nga jashtë", IsPrimary = true, SortOrder = 0 },
                new PropertyImage { Id = 121, PropertyId = 108, ImageUrl = "/images/seed/108-2.svg", AltText = "Dhoma e gjumit", IsPrimary = false, SortOrder = 1 },
                new PropertyImage { Id = 122, PropertyId = 108, ImageUrl = "/images/seed/108-3.svg", AltText = "Kuzhina", IsPrimary = false, SortOrder = 2 },
                new PropertyImage { Id = 123, PropertyId = 109, ImageUrl = "/images/seed/109-1.svg", AltText = "Pamje nga jashtë", IsPrimary = true, SortOrder = 0 },
                new PropertyImage { Id = 124, PropertyId = 109, ImageUrl = "/images/seed/109-2.svg", AltText = "Dhoma e ndenjes", IsPrimary = false, SortOrder = 1 },
                new PropertyImage { Id = 125, PropertyId = 109, ImageUrl = "/images/seed/109-3.svg", AltText = "Kuzhina", IsPrimary = false, SortOrder = 2 });
        }


    }
}
