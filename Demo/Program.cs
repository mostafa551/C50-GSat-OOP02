namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {


            // Part 01 : Theoretical Questions

            #region Question 1
            //a) struct: copied by value and is best for small data and donot use all OOP rules | class: copied by ref, use inheritance and null is the default value.
            //b)  as class default value is null, class give more flexibility when managing complex relationships, database connections in addition excess RAM can cause App to slow down and freeze.
            #endregion

            #region Question 2
            //a) Shipment.
            //b) ExpressShipment.
            //c) ExpressShipment inherits: TrackingCode.
            //d) Because it promotes code reusability and maintainability.
            #endregion

            // Part 02 : Practical


            // 1. Create Delivery Center

            Console.Write("Enter Center Name: ");
            string centerName = Console.ReadLine() ?? "";

            DeliveryCenter center = new DeliveryCenter(centerName);


            // Helper function to read common shipment data

            (string, string, decimal, decimal, DeliveryAddress)
                ReadCommonData()
            {
                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine() ?? "";

                Console.Write("Description: ");
                string description = Console.ReadLine() ?? "";

                Console.Write("Weight: ");
                decimal weight = decimal.Parse(Console.ReadLine() ?? "0");

                Console.Write("Delivery Fee: ");
                decimal deliveryFee = decimal.Parse(Console.ReadLine() ?? "0");

                Console.Write("City: ");
                string city = Console.ReadLine() ?? "";

                Console.Write("Street: ");
                string street = Console.ReadLine() ?? "";

                Console.Write("Building Number: ");
                int buildingNumber = int.Parse(Console.ReadLine() ?? "0");

                DeliveryAddress address =
                    new DeliveryAddress(city, street, buildingNumber);

                return (
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    address
                );
            }


            // 2. Standard Shipment

            Console.WriteLine("\n===== STANDARD SHIPMENT =====");

            var standardData = ReadCommonData();

            StandardShipment standard = new StandardShipment(
                standardData.Item1,
                standardData.Item2,
                standardData.Item3,
                standardData.Item4,
                standardData.Item5
            );


            // 3. Express Shipment

            Console.WriteLine("\n===== EXPRESS SHIPMENT =====");

            var expressData = ReadCommonData();

            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine() ?? "0");

            ExpressShipment express = new ExpressShipment(
                expressData.Item1,
                expressData.Item2,
                expressData.Item3,
                expressData.Item4,
                expressData.Item5,
                extraFee
            );


            // 4. International Shipment

            Console.WriteLine("\n===== INTERNATIONAL SHIPMENT =====");

            var internationalData = ReadCommonData();

            Console.Write("Destination Country: ");
            string country = Console.ReadLine() ?? "";

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine() ?? "0");

            InternationalShipment international =
                new InternationalShipment(
                    internationalData.Item1,
                    internationalData.Item2,
                    internationalData.Item3,
                    internationalData.Item4,
                    internationalData.Item5,
                    country,
                    customsFee
                );


            // 5. Add Shipments

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);


            // 6. Print All Shipments

            center.PrintAllShipments();


            // 7. Search Using String Indexer

            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine() ?? "";

            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }


            // 8. Remove Shipment

            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine() ?? "";

            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment removed successfully!");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }


            // 9. Print Remaining Shipments

            center.PrintAllShipments();

        }
    }
}
