using System;
using QuantityMeasurementApp.Model;
using QuantityMeasurementApp.service;

namespace QuantityMeasurementApp.Menu
{
    public class MeasurementMenu
    {
        public void ShowMenu()
        {
            Console.WriteLine("====== Quantity Measurement App ======");
            Console.WriteLine("1. Check Feet Measurement Equality");
            Console.WriteLine("2. Check Inches Measurement Equality");
            Console.WriteLine("0. Exit");
            Console.Write("Enter your choice: ");

            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    CheckFeetEquality();
                    break;

                case 2:
                    CheckInchesEquality();
                    break;

                case 0:
                    Console.WriteLine("Exiting application...");
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }

        private void CheckFeetEquality()
        {
            Console.Write("Enter first value (in feet): ");
            double value1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter second value (in feet): ");
            double value2 = Convert.ToDouble(Console.ReadLine());

            Feet feet1 = new Feet(value1);
            Feet feet2 = new Feet(value2);

            QuantityMeasurementService service = new QuantityMeasurementService();

            bool result = service.CheckFeetEquality(feet1, feet2);

            Console.WriteLine();
            Console.WriteLine($"Input: {value1} ft and {value2} ft");
            Console.WriteLine($"Output: Equal ({result.ToString().ToLower()})");
        }

        private void CheckInchesEquality()
        {
            Console.Write("Enter first value (in inches): ");
            double value1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter second value (in inches): ");
            double value2 = Convert.ToDouble(Console.ReadLine());

            Inches inch1 = new Inches(value1);
            Inches inch2 = new Inches(value2);

            QuantityMeasurementService service = new QuantityMeasurementService();

            bool result = service.CheckInchesEquality(inch1, inch2);

            Console.WriteLine();
            Console.WriteLine($"Input: {value1} inch and {value2} inch");
            Console.WriteLine($"Output: Equal ({result.ToString().ToLower()})");
        }
    }
}