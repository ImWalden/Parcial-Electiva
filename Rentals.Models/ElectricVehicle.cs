namespace Rentals.Models
{
    public class ElectricVehicle : Vehicle
    {
        public double BatteryLevel { get; private set; }

        public ElectricVehicle(string brand) : base(brand)
        {
            BatteryLevel = 100;
        }

        public void ChargeBattery()
        {
            double maxCharge = 100 - (Mileage / 1000);
            if (maxCharge < 0) maxCharge = 0;
            BatteryLevel = maxCharge;
        }
    }
}
