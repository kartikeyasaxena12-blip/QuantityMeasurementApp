using System;
using QuantityMeasurementModelLayer.Enums;
using QuantityMeasurementModelLayer.Models;
using QuantityMeasurementModelLayer.DTOs;
using QuantityMeasurementApp.Controllers;
using QuantityMeasurementApp.Interface;

namespace QuantityMeasurementApp.Menu
{
    public class QuantityMeasurementAppMenu : IQuantityMeasurementAppMenu
    {
        private readonly QuantityMeasurementController controller;

        //  Inject Controller
        public QuantityMeasurementAppMenu(QuantityMeasurementController controller)
        {
            this.controller = controller;
        }

        public void Run()
        {
            bool terminateProgram = false;

            while (!terminateProgram)
            {
                Console.WriteLine("\n-----------------------");
                Console.WriteLine("Quantity Measurement App");
                Console.WriteLine("-----------------------");
                Console.WriteLine("1. Length Measurement");
                Console.WriteLine("2. Weight Measurement");
                Console.WriteLine("3. Volume Measurement");
                Console.WriteLine("4. Temperature Measurement");
                Console.WriteLine("5. Exit");
                Console.Write("Select an option: ");

                string menuChoice = Console.ReadLine() ?? "";

                switch (menuChoice)
                {
                    case "1":
                        RunCategory<LengthUnit>("Length", "0:Inches, 1:Feet, 2:Yards, 3:CM");
                        break;
                    case "2":
                        RunCategory<WeightUnit>("Weight", "0:Grams, 1:Kilograms, 2:Pounds");
                        break;
                    case "3":
                        RunCategory<VolumeUnit>("Volume", "0:Liter, 1:MilliLiter, 2:Gallon");
                        break;
                    case "4":
                        RunCategory<TemperatureUnit>("Temperature", "0:Celsius, 1:Fahrenheit, 2:Kelvin");
                        break;
                    case "5":
                        terminateProgram = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        private void RunCategory<T>(string categoryTitle, string unitOptions) where T : struct, Enum
        {
            bool goBack = false;

            while (!goBack)
            {
                Console.WriteLine($"\n--- {categoryTitle} Measurement ---");
                Console.WriteLine("1. Conversion\n2. Comparison\n3. Addition\n4. Subtraction\n5. Divide\n6. Back");
                Console.Write("Select an action: ");

                string actionChoice = Console.ReadLine() ?? "";

                switch (actionChoice)
                {
                    case "1": HandleConversion<T>(unitOptions); break;
                    case "2": HandleComparison<T>(unitOptions); break;
                    case "3": HandleAddition<T>(unitOptions); break;
                    case "4": HandleSubtraction<T>(unitOptions); break;
                    case "5": HandleDivision<T>(unitOptions); break;
                    case "6": goBack = true; break;
                    default:
                        Console.WriteLine("Invalid Choice. Please try again.");
                        break;
                }
            }
        }

        private Quantity<T> ReadQuantity<T>(string label) where T : struct, Enum
        {
            Console.Write($"Value {label}: ");
            double value = double.Parse(Console.ReadLine()!);

            Console.Write($"Unit {label} Index: ");
            T unit = (T)(object)int.Parse(Console.ReadLine()!);

            return new Quantity<T>(value, unit); 
        }

        private void HandleComparison<T>(string unitOptions) where T : struct, Enum
        {
            try
            {
                Console.WriteLine($"\n{unitOptions}");
                var q1 = ReadQuantity<T>("1");
                var q2 = ReadQuantity<T>("2");

                var result = controller.Compare(q1, q2);

                Console.WriteLine($"\nResult: {q1} {(result.AreEqual ? "==" : "!=")} {q2}");
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }

        private void HandleConversion<T>(string unitOptions) where T : struct, Enum
        {
            try
            {
                Console.WriteLine($"\n{unitOptions}");
                var q = ReadQuantity<T>("");

                Console.Write("Target Unit Index: ");
                T target = (T)(object)int.Parse(Console.ReadLine()!);

                var result = controller.Convert(q, target);

                Console.WriteLine($"Result: {result.Value} {result.UnitSymbol}");
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }

        private void HandleAddition<T>(string unitOptions) where T : struct, Enum
        {
            try
            {
                Console.WriteLine($"\n{unitOptions}");
                var q1 = ReadQuantity<T>("1");
                var q2 = ReadQuantity<T>("2");

                var result = controller.Add(q1, q2);

                Console.WriteLine($"Result: {result.Value} {result.UnitSymbol}");
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }

        private void HandleSubtraction<T>(string unitOptions) where T : struct, Enum
        {
            try
            {
                Console.WriteLine($"\n{unitOptions}");
                var q1 = ReadQuantity<T>("1");
                var q2 = ReadQuantity<T>("2");

                var result = controller.Subtract(q1, q2);

                Console.WriteLine($"Result: {result.Value} {result.UnitSymbol}");
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }

        private void HandleDivision<T>(string unitOptions) where T : struct, Enum
        {
            try
            {
                Console.WriteLine($"\n{unitOptions}");
                var q1 = ReadQuantity<T>("1");
                var q2 = ReadQuantity<T>("2");

                var result = controller.Divide(q1, q2);

                Console.WriteLine($"Result Ratio: {result.Ratio}");
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }
    }
}