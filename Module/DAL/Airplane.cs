
namespace mcv_project2024.Module.DAL
{
    public class Airplane

    {
        public int AirplaneId { get; set; }
        public string Manufacturer { get; set; } = string.Empty;
        public string Nickname { get; set; } = string.Empty;
        public int YearOfManufacture { get; set; }
        public string ImageUrl { get; set; } = string.Empty;

        public Airplane(string manufacturer, string nickname, int yearOfManufacture, string imageUrl)
        {
            Manufacturer = manufacturer;
            Nickname = nickname;
            YearOfManufacture = yearOfManufacture;
            ImageUrl = imageUrl;
        }

        public Airplane() { }
    }
}