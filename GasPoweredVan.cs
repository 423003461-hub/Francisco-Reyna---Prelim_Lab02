using System;

namespace GreenTransit
{
    class GasPoweredVan : Vehicle
    {
        private double fuelLevel;

        public double FuelLevel
        {
            get { return fuelLevel; }
            set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentException("Fuel must be between 0 and 100.");
                fuelLevel = value;
            }
        }

        public GasPoweredVan(string id, string model, double fuel)
            : base(id, model)
        {
            FuelLevel = fuel;
        }

        public override double CalculateRange()
        {
            if (FuelLevel < 5)
                throw new InvalidOperationException("Fuel too low for range calculation.");

            return FuelLevel * 1.5;
        }
    }
}