using System;

namespace OOP_Session05
{
    public class ExpressShipment : Shipment
    {
        public decimal ExtraFee { get; set; }
        public override string ShipmentType => "Express";
        public override decimal EstimatedCost => DeliveryFee + (Weight * 10) + ExtraFee;

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, decimal extraFee, DeliveryAddress destination, string status = "Out For Delivery")
            : base(trackingCode, description, weight, deliveryFee, destination, status)
        {
            ExtraFee = extraFee;
            Console.WriteLine("Express Shipment Created");
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public override decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
    }
}