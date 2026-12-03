using roureTaskoop3.SmartDeliverySystem;

namespace roureTaskoop3
{
    internal class Program
    {
        static string ReadText(string message)
        {
            Console.Write(message);
            return Console.ReadLine();
        }

        static decimal ReadDecimal(string message)
        {
            decimal number;
            Console.Write(message);
            while (!decimal.TryParse(Console.ReadLine(), out number))
            {
                Console.Write("Invalid number, try again: ");
            }
            return number;
        }

        static DeliveryAddress ReadAddress()
        {
            string city = ReadText("City: ");
            string street = ReadText("Street: ");
            return new DeliveryAddress(city, street);
        }
        static StandardShipment CreateStandardShipment()
        {
            Console.WriteLine("--- Standard Shipment ---");
            while (true)
            {
                try
                {
                    string code = ReadText("Tracking Code: ");
                    string desc = ReadText("Description: ");
                    decimal weight = ReadDecimal("Weight (KG): ");
                    decimal fee = ReadDecimal("Delivery Fee: ");
                    DeliveryAddress address = ReadAddress();

                    return new StandardShipment(code, desc, weight, fee, address);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("Error: " + ex.Message + " Please enter the data again.");
                }
            }
        }

        static ExpressShipment CreateExpressShipment()
        {
            Console.WriteLine("--- Express Shipment ---");
            while (true)
            {
                try
                {
                    string code = ReadText("Tracking Code: ");
                    string desc = ReadText("Description: ");
                    decimal weight = ReadDecimal("Weight (KG): ");
                    decimal fee = ReadDecimal("Delivery Fee: ");
                    DeliveryAddress address = ReadAddress();
                    decimal extra = ReadDecimal("Extra Fee: ");

                    return new ExpressShipment(code, desc, weight, fee, address, extra);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("Error: " + ex.Message + " Please enter the data again.");
                }
            }
        }

        static InternationalShipment CreateInternationalShipment()
        {
            Console.WriteLine("--- International Shipment ---");
            while (true)
            {
                try
                {
                    string code = ReadText("Tracking Code: ");
                    string desc = ReadText("Description: ");
                    decimal weight = ReadDecimal("Weight (KG): ");
                    decimal fee = ReadDecimal("Delivery Fee: ");
                    DeliveryAddress address = ReadAddress();
                    string country = ReadText("Destination Country: ");
                    decimal customs = ReadDecimal("Customs Fee: ");

                    return new InternationalShipment(code, desc, weight, fee, address, country, customs);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("Error: " + ex.Message + " Please enter the data again.");
                }
            }
        }
        static void Main(string[] args)
        {
            string centerName = ReadText("Enter Delivery Center Name: ");
            DeliveryCenter center = new DeliveryCenter(centerName);
            Console.WriteLine();
            StandardShipment standard = CreateStandardShipment();
            Console.WriteLine();
            ExpressShipment express = CreateExpressShipment();
            Console.WriteLine();
            InternationalShipment international = CreateInternationalShipment();
            Console.WriteLine();
            if (center.AddShipment(standard)) Console.WriteLine("Shipment Added Successfully.");
            if (center.AddShipment(express)) Console.WriteLine("Shipment Added Successfully.");
            if (center.AddShipment(international)) Console.WriteLine("Shipment Added Successfully.");
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("Delivery Center : " + center.CenterName);
            Console.WriteLine("========================================");
            Console.WriteLine();
            center.PrintAllShipments();
            string searchCode = ReadText("Enter Tracking Code to Search: ");
            Shipment found = center[searchCode];
            Console.WriteLine();
            if (found != null)
            {
                Console.WriteLine("Shipment Found:");
                Console.WriteLine();
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }
            Console.WriteLine();
            string removeCode = ReadText("Enter Tracking Code to Remove: ");
            Console.WriteLine();
            if (center.RemoveShipment(removeCode))
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment Not Found.");
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("========================================");
            Console.WriteLine();
            center.PrintAllShipments();

            Console.ReadLine();
        }
    }
}