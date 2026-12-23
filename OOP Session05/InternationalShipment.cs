using System;

namespace OOP_Session05
{
    public class InternationalShipment : Shipment
    {
        public override string ShipmentType => "International";
        public override decimal EstimatedCost => DeliveryFee + (Weight * 20) + 50;

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string status = "Delivered")
            : base(trackingCode, description, weight, deliveryFee, destination, status)
        {
            Console.WriteLine("International Shipment Created");
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code       : {TrackingCode}");
            Console.WriteLine($"Destination Country : {Destination.Country}");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
        }

        public override decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
    }
}