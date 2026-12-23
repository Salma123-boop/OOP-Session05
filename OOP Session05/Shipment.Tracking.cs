namespace OOP_Session05
{
    public abstract partial class Shipment
    {
        private string _trackingStatus;

        public string TrackingStatus
        {
            get => _trackingStatus;
            protected set => _trackingStatus = value;
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is {TrackingStatus}.";
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }

        partial void OnTrackingStatusChanged(string newStatus);
    }
}