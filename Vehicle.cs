using System;

namespace GreenTransit
{
    abstract class Vehicle
    {
        private string vehicleID;
        private string modelName;

        public string VehicleID
        {
            get { return vehicleID; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Vehicle ID cannot be empty.");
                vehicleID = value;
            }
        }

        public string ModelName
        {
            get { return modelName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Model Name cannot be empty.");
                modelName = value;
            }
        }

        public Vehicle(string id, string model)
        {
            VehicleID = id;
            ModelName = model;
        }

        public virtual double CalculateRange()
        {
            return 0;
        }
    }
}