namespace Rentals.Models
{
    public class Vehicle
    {
        public string Brand { get; set; }
        public double Mileage { get; protected set; }

        public Vehicle(string brand)
        {
            Brand = brand;
            Mileage = 0;
        }

        public void Drive(double kilometers)
        {
            Mileage += kilometers;
        }
    }
}
