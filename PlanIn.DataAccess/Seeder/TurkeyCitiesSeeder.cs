using Microsoft.EntityFrameworkCore;
using PlanIn.Entities.Entity;

namespace PlanIn.DataAccess.Seeder;

public class TurkeyCitiesSeeder
{
    public static void SeedTurkeyCities(ModelBuilder modelBuilder)
    {
        // Türkiye ülkesi
        modelBuilder.Entity<Country>().HasData(
            new Country { Id = 1, Name = "Türkiye" }
        );

        // Türkiye'deki tüm iller (81 il)
        var cities = new List<City>
        {
            new City { Id = 1, Name = "Adana", CountryId = 1 },
            new City { Id = 2, Name = "Adıyaman", CountryId = 1 },
            new City { Id = 3, Name = "Afyonkarahisar", CountryId = 1 },
            new City { Id = 4, Name = "Ağrı", CountryId = 1 },
            new City { Id = 5, Name = "Amasya", CountryId = 1 },
            new City { Id = 6, Name = "Ankara", CountryId = 1 },
            new City { Id = 7, Name = "Antalya", CountryId = 1 },
            new City { Id = 8, Name = "Artvin", CountryId = 1 },
            new City { Id = 9, Name = "Aydın", CountryId = 1 },
            new City { Id = 10, Name = "Balıkesir", CountryId = 1 },
            new City { Id = 11, Name = "Bilecik", CountryId = 1 },
            new City { Id = 12, Name = "Bingöl", CountryId = 1 },
            new City { Id = 13, Name = "Bitlis", CountryId = 1 },
            new City { Id = 14, Name = "Bolu", CountryId = 1 },
            new City { Id = 15, Name = "Burdur", CountryId = 1 },
            new City { Id = 16, Name = "Bursa", CountryId = 1 },
            new City { Id = 17, Name = "Çanakkale", CountryId = 1 },
            new City { Id = 18, Name = "Çankırı", CountryId = 1 },
            new City { Id = 19, Name = "Çorum", CountryId = 1 },
            new City { Id = 20, Name = "Denizli", CountryId = 1 },
            new City { Id = 21, Name = "Diyarbakır", CountryId = 1 },
            new City { Id = 22, Name = "Edirne", CountryId = 1 },
            new City { Id = 23, Name = "Elazığ", CountryId = 1 },
            new City { Id = 24, Name = "Erzincan", CountryId = 1 },
            new City { Id = 25, Name = "Erzurum", CountryId = 1 },
            new City { Id = 26, Name = "Eskişehir", CountryId = 1 },
            new City { Id = 27, Name = "Gaziantep", CountryId = 1 },
            new City { Id = 28, Name = "Giresun", CountryId = 1 },
            new City { Id = 29, Name = "Gümüşhane", CountryId = 1 },
            new City { Id = 30, Name = "Hakkâri", CountryId = 1 },
            new City { Id = 31, Name = "Hatay", CountryId = 1 },
            new City { Id = 32, Name = "Isparta", CountryId = 1 },
            new City { Id = 33, Name = "Mersin", CountryId = 1 },
            new City { Id = 34, Name = "İstanbul", CountryId = 1 },
            new City { Id = 35, Name = "İzmir", CountryId = 1 },
            new City { Id = 36, Name = "Kars", CountryId = 1 },
            new City { Id = 37, Name = "Kastamonu", CountryId = 1 },
            new City { Id = 38, Name = "Kayseri", CountryId = 1 },
            new City { Id = 39, Name = "Kırklareli", CountryId = 1 },
            new City { Id = 40, Name = "Kırşehir", CountryId = 1 },
            new City { Id = 41, Name = "Kocaeli", CountryId = 1 },
            new City { Id = 42, Name = "Konya", CountryId = 1 },
            new City { Id = 43, Name = "Kütahya", CountryId = 1 },
            new City { Id = 44, Name = "Malatya", CountryId = 1 },
            new City { Id = 45, Name = "Manisa", CountryId = 1 },
            new City { Id = 46, Name = "Kahramanmaraş", CountryId = 1 },
            new City { Id = 47, Name = "Mardin", CountryId = 1 },
            new City { Id = 48, Name = "Muğla", CountryId = 1 },
            new City { Id = 49, Name = "Muş", CountryId = 1 },
            new City { Id = 50, Name = "Nevşehir", CountryId = 1 },
            new City { Id = 51, Name = "Niğde", CountryId = 1 },
            new City { Id = 52, Name = "Ordu", CountryId = 1 },
            new City { Id = 53, Name = "Rize", CountryId = 1 },
            new City { Id = 54, Name = "Sakarya", CountryId = 1 },
            new City { Id = 55, Name = "Samsun", CountryId = 1 },
            new City { Id = 56, Name = "Siirt", CountryId = 1 },
            new City { Id = 57, Name = "Sinop", CountryId = 1 },
            new City { Id = 58, Name = "Sivas", CountryId = 1 },
            new City { Id = 59, Name = "Tekirdağ", CountryId = 1 },
            new City { Id = 60, Name = "Tokat", CountryId = 1 },
            new City { Id = 61, Name = "Trabzon", CountryId = 1 },
            new City { Id = 62, Name = "Tunceli", CountryId = 1 },
            new City { Id = 63, Name = "Şanlıurfa", CountryId = 1 },
            new City { Id = 64, Name = "Uşak", CountryId = 1 },
            new City { Id = 65, Name = "Van", CountryId = 1 },
            new City { Id = 66, Name = "Yozgat", CountryId = 1 },
            new City { Id = 67, Name = "Zonguldak", CountryId = 1 },
            new City { Id = 68, Name = "Aksaray", CountryId = 1 },
            new City { Id = 69, Name = "Bayburt", CountryId = 1 },
            new City { Id = 70, Name = "Karaman", CountryId = 1 },
            new City { Id = 71, Name = "Kırıkkale", CountryId = 1 },
            new City { Id = 72, Name = "Batman", CountryId = 1 },
            new City { Id = 73, Name = "Şırnak", CountryId = 1 },
            new City { Id = 74, Name = "Bartın", CountryId = 1 },
            new City { Id = 75, Name = "Ardahan", CountryId = 1 },
            new City { Id = 76, Name = "Iğdır", CountryId = 1 },
            new City { Id = 77, Name = "Yalova", CountryId = 1 },
            new City { Id = 78, Name = "Karabük", CountryId = 1 },
            new City { Id = 79, Name = "Kilis", CountryId = 1 },
            new City { Id = 80, Name = "Osmaniye", CountryId = 1 },
            new City { Id = 81, Name = "Düzce", CountryId = 1 }
        };

        modelBuilder.Entity<City>().HasData(cities);
    }
}