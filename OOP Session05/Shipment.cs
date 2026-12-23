using System;

namespace OOP_Session05
{
    public abstract partial class Shipment : ITrackable, IInsurable
    {
        public static int TotalShipmentsCreated;

        private string _trackingCode = string.Empty;
        private string _description = string.Empty;
        private decimal _weight;
        private decimal _deliveryFee;
        private DeliveryAddress _destination = null!;

        public string TrackingCode
        {
            get => _trackingCode;
            set => _trackingCode = !string.IsNullOrWhiteSpace(value) ? value : "UNKNOWN";
        }

        public string Description
        {
            get => _description;
            set => _description = !string.IsNullOrWhiteSpace(value) ? value : "No Description";
        }

        public decimal Weight
        {
            get => _weight;
            set => _weight = value > 0 ? value : 1;
        }

        public decimal DeliveryFee
        {
            get => _deliveryFee;
            set => _deliveryFee = value >= 0 ? value : 0;
        }

        public DeliveryAddress Destination
        {
            get => _destination;
            set => _destination = value ?? new DeliveryAddress("Cairo", "Egypt");
        }

        public abstract decimal EstimatedCost { get; }
        public abstract string ShipmentType { get; }

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        protected Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string initialStatus = "In Transit")
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
            _trackingStatus = initialStatus;

            TotalShipmentsCreated++;
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        public abstract void PrintShipment();
        public abstract decimal CalculateInsurance();

        public virtual Shipment CopyShipment()
        {
            return ShallowCopy();
        }

        public Shipment ShallowCopy()
        {
            return (Shipment)this.MemberwiseClone();
        }

        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)this.MemberwiseClone();
            copy.Destination = new DeliveryAddress(this.Destination.City, this.Destination.Country);
            return copy;
        }

        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }
}