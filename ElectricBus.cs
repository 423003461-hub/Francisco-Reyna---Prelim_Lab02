using System;

namespace GreenTransit
{
    class ElectricBus : Vehicle
    {
        private double batteryPercent;

        public double BatteryPercent
        {
            get { return batteryPercent; }
            set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentException("Battery must be between 0 and 100.");
                batteryPercent = value;
            }
        }

        public ElectricBus(string id, string model, double battery)
            : base(id, model)
        {
            BatteryPercent = battery;
        }

        public override double CalculateRange()
        {
            if (BatteryPercent < 5)
                throw new InvalidOperationException("Battery too low for range calculation.");

            return BatteryPercent * 2;
        }
    }
}