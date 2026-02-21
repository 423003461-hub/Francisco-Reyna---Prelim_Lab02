using System;

namespace GreenTransit
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("=== GREEN TRANSIT SYSTEM ===");

                Console.WriteLine("\nEnter Electric Bus Details:");
                Console.Write("Vehicle ID: ");
                string busID = Console.ReadLine();

                Console.Write("Model Name: ");
                string busModel = Console.ReadLine();

                Console.Write("Battery Percentage (0-100): ");
                double battery = Convert.ToDouble(Console.ReadLine());

                Vehicle bus = new ElectricBus(busID, busModel, battery);

               
                Console.WriteLine("\nEnter Gas Powered Van Details:");
                Console.Write("Vehicle ID: ");
                string vanID = Console.ReadLine();

                Console.Write("Model Name: ");
                string vanModel = Console.ReadLine();

                Console.Write("Fuel Level (0-100): ");
                double fuel = Convert.ToDouble(Console.ReadLine());

                Vehicle van = new GasPoweredVan(vanID, vanModel, fuel);

                
                Console.WriteLine("\n=== RANGE RESULTS ===");
                Console.WriteLine("Bus Range: " + bus.CalculateRange() + " km");
                Console.WriteLine("Van Range: " + van.CalculateRange() + " km");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Input Error: " + ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Operation Error: " + ex.Message);
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid number input.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected Error: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("\nSystem Shutdown");
            }
        }
    }
}