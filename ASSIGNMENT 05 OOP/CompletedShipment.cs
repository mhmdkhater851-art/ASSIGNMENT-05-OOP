using System;
using System.Collections.Generic;
using System.Text;

namespace ASSIGNMENT_05_OOP
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string? trackingCode, string? description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost => throw new NotImplementedException();

        public override void PrintShipment()
        {
            throw new NotImplementedException();
        }
        public override Shipment CopyShipment()
        {
            return new CompletedShipment(this.TrackingCode, this.Description, this.Weight, this.DeliveryFee, this.Destination);
        }
        public override Shipment DeepCopy()
        {
            DeliveryAddress newAddress = new DeliveryAddress(this.Destination.City, this.Destination.Street, this.Destination.BuildingNumber);
            return new CompletedShipment(this.TrackingCode, this.Description, this.Weight, this.DeliveryFee, newAddress);
        }
    }
}
