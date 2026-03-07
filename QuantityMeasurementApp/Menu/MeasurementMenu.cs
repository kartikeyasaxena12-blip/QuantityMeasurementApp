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
            Console.WriteLine("1. Compare Length Quantities");
            Console.WriteLine("0. Exit");

            Console.Write("Enter your choice: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    CompareLength();
                    break;

                case 0:
                    Console.WriteLine("Exiting application...");
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }

        private void CompareLength()
        {
            Console.Write("Enter first value: ");
            double v1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter unit (feet/inch): ");
            string u1 = Console.ReadLine().ToLower();

            Console.Write("Enter second value: ");
            double v2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter unit (feet/inch): ");
            string u2 = Console.ReadLine().ToLower();

            LengthUnit unit1 = u1 == "feet" ? LengthUnit.Feet : LengthUnit.Inch;
            LengthUnit unit2 = u2 == "feet" ? LengthUnit.Feet : LengthUnit.Inch;

            QuantityLength q1 = new QuantityLength(v1, unit1);
            QuantityLength q2 = new QuantityLength(v2, unit2);

            QuantityMeasurementService service = new QuantityMeasurementService();

            bool result = service.CheckEquality(q1, q2);

            Console.WriteLine();
            Console.WriteLine($"Input: Quantity({v1}, \"{u1}\") and Quantity({v2}, \"{u2}\")");
            Console.WriteLine($"Output: Equal ({result.ToString().ToLower()})");
        }
    }
}