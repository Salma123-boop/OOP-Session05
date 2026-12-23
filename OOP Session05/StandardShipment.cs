using System;

namespace OOP_Session05
{
    public class StandardShipment : Shipment
    {
        public override string ShipmentType => "Standard";
        public override decimal EstimatedCost => DeliveryFee + (Weight * 10);

        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string status = "In Transit")
            : base(trackingCode, description, weight, deliveryFee, destination, status)
        {
            Console.WriteLine("Standard Shipment Created");
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public override decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }
}