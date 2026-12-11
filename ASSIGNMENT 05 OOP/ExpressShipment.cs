using System;
using System.Collections.Generic;
using System.Text;

namespace ASSIGNMENT_05_OOP
{
    internal class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal extraFee;
        public ExpressShipment(string? trackingCode, string? description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }




        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                {
                    extraFee = value;
                }
                else
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "ExtraFee must be greater than or equal to 0.");
                }
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\n ExpressShipment \n");
            Console.WriteLine($"---Tracking Code: {TrackingCode} \n Description: {Description} \n Weight: {Weight} \n KG Delivery Fee: {DeliveryFee} \n EGP Destination: {Destination.GetFullAddress()} \n Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine($" ExtraFee: {ExtraFee}");
            Console.WriteLine("\n-----------------------------------------------\n");
        }

        public string GetTrackingStatus()
        {
            if (TrackingCode != null)
            {
                return $"Shipment {TrackingCode} is Out for Delivery.";
            }
            return "No Shipment";
        }

        public decimal CalculateInsurance()
        {
            if (TrackingCode != null)
            {
                return EstimatedCost * 0.08m;
            }
            return 0m;
        }

        public override Shipment CopyShipment()
        {
            return new ExpressShipment(this.TrackingCode, this.Description, this.Weight, this.DeliveryFee, this.Destination, this.extraFee);
        }
        public override Shipment DeepCopy()
        {
            DeliveryAddress newAddress = new DeliveryAddress(this.Destination.City, this.Destination.Street, this.Destination.BuildingNumber);
            return new ExpressShipment(this.TrackingCode, this.Description, this.Weight, this.DeliveryFee, newAddress, this.ExtraFee);
        }
    }
}
