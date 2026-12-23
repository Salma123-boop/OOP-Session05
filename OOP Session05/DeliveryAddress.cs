namespace OOP_Session05
{
    public class DeliveryAddress
    {
        public string City { get; set; }
        public string Country { get; set; }

        public DeliveryAddress(string city, string country)
        {
            City = city;
            Country = country;
        }
    }
}