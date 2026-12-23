using System;
using System.Collections.Generic;

namespace OOP_Session05
{
    public class DeliveryCenter
    {
        private List<Shipment> _shipments = new List<Shipment>();

        public void AddShipment(Shipment shipment)
        {
            _shipments.Add(shipment);
        }

        public void PrintAllShipments()
        {
            DeliveryUtilities.PrintSystemTitle("Delivery Center");
            foreach (var shipment in _shipments)
            {
                shipment.PrintShipment();
                Console.WriteLine("--------------------------------------");
            }
        }

        public void PrintTrackingStatuses()
        {
            foreach (ITrackable t in _shipments)
            {
                Console.WriteLine(t.GetTrackingStatus());
            }
        }
    }
}