using System;

namespace ASSIGNMENT_05_OOP
{
    public abstract partial class Shipment
    {
        private string trackingStatus;

        public string GetTrackingStatus()
        {
            return trackingStatus;
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            trackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }

        partial void OnTrackingStatusChanged(string newStatus);
    }
}