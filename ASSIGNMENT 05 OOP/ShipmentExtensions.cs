using System;
using System.Collections.Generic;
using System.Text;

namespace ASSIGNMENT_05_OOP
{
    internal static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            string type = shipment.GetType().Name.Replace("Shipment", "");
            string status = (shipment is ITrackable trackable) ? trackable.GetTrackingStatus() : "Unknown";
            return $"{shipment.TrackingCode} | {type} | {shipment.Weight} KG | {status}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            if (shipment is ITrackable trackable)
                return trackable.GetTrackingStatus() == "Delivered";
            return false;
        }
    }
}
