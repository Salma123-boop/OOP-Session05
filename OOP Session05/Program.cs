using System;

namespace OOP_Session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryUtilities.PrintSystemTitle();

            Console.WriteLine("\nCreating Shipments..");
            var addr1 = new DeliveryAddress("Cairo", "Egypt");
            var addr2 = new DeliveryAddress("Alexandria", "Egypt");
            var addr3 = new DeliveryAddress("Berlin", "Germany");

            var s1 = new StandardShipment("SH001", "Laptop", 3, 65, addr1, "In Transit");
            var s2 = new ExpressShipment("SH002", "Documents", 2, 50, 30, addr2, "Out For Delivery");
            var s3 = new InternationalShipment("SH003", "Parts", 8, 50, addr3, "Delivered");

            Console.WriteLine($"\nTotal Shipments Created: {Shipment.GetTotalShipmentsCreated()}");

            var center = new DeliveryCenter();
            center.AddShipment(s1);
            center.AddShipment(s2);
            center.AddShipment(s3);

            Console.WriteLine("\n--- Assignment 04 Demo ---");
            center.PrintAllShipments();

            Console.WriteLine("Tracking Status:");
            center.PrintTrackingStatuses();

            Console.WriteLine("\nInsurance:");
            Console.WriteLine($"Standard Shipment Insurance: {s1.CalculateInsurance():F2} EGP");
            Console.WriteLine($"Express Shipment Insurance: {s2.CalculateInsurance():F2} EGP");
            Console.WriteLine($"International Shipment Insurance: {s3.CalculateInsurance():F2} EGP");

            ITrackable[] trackables = { s1, s2, s3 };
            IInsurable[] insurables = { s1, s2, s3 };
            Console.WriteLine("\nInterface Polymorphism Verified.");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("\nObject Copying");
            Shipment assignedShipment = s1;
            Console.WriteLine($"Original Shipment : {s1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {assignedShipment.TrackingCode}");
            Console.WriteLine($"Same Object: {ReferenceEquals(s1, assignedShipment)}");

            Console.WriteLine("\nShallow Copy");
            Shipment shallowCopy = s1.ShallowCopy();
            Console.WriteLine($"Original Shipment Address: {s1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address  : {shallowCopy.Destination.City}");
            Console.WriteLine("Changing copied shipment address...");
            shallowCopy.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address: {s1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address  : {shallowCopy.Destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object: {ReferenceEquals(s1.Destination, shallowCopy.Destination)}");

            s1.Destination.City = "Cairo";

            Console.WriteLine("\nDeep Copy");
            Shipment deepCopy = s1.DeepCopy();
            Console.WriteLine($"Original Shipment Address: {s1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address  : {deepCopy.Destination.City}");
            Console.WriteLine("Changing copied shipment address...");
            deepCopy.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address: {s1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address  : {deepCopy.Destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object: {ReferenceEquals(s1.Destination, deepCopy.Destination)}");

            Console.WriteLine("\nExtension Methods");
            Console.WriteLine(s1.GetSummary());
            Console.WriteLine(s2.GetSummary());
            Console.WriteLine(s3.GetSummary());
            Console.WriteLine($"SH001 Is Delivered: {s1.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered: {s3.IsDelivered()}");

            Console.WriteLine("\nTracking Status");
            s1.UpdateTrackingStatus("Out For Delivery");

            Console.WriteLine("\nStatic Utilities");
            DeliveryUtilities.PrintSystemTitle("Delivery Center");
            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");

            Console.WriteLine("\nPartial Method");
            s1.UpdateTrackingStatus("Delivered");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Assignment Completed");
        }
    }
}