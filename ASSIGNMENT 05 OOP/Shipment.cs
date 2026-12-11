using System;
using System.Collections.Generic;
using System.Text;

namespace ASSIGNMENT_05_OOP
{
    public abstract partial class Shipment : ITrackable
    {
        private string? trackingCode;
        private string? description;
        private decimal weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;
        public static int TotalShipmentsCreated;


        #region CTOR
        public Shipment(string? trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            destination = default;
            trackingStatus = "Ready";
        }
        public Shipment(string? trackingCode, string? description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
            trackingStatus = "Ready";
            TotalShipmentsCreated++;

        }
        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }
        #endregion

        #region Property

        public DeliveryAddress Destination
        {
            get { return destination; }
            set { destination = value; }
        }

        public string? TrackingCode
        {
            get
            {
                return trackingCode;
            }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }
            }
        }
        public string? Description
        {
            get
            {
                return description;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }

            }
        }
        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }

            }
        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }

            }
        }

        public abstract decimal EstimatedCost
        {
            get;
        }
        #endregion

        #region Methods
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;

            }

        }
        public abstract void PrintShipment();


        public decimal UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
            return weight;
        }
        public decimal UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (newWeight > 0 && packingWeight >= 0)
                Weight = newWeight + packingWeight;
            return weight;
        }

        public abstract Shipment CopyShipment();

        public Shipment ShallowCopy()
        {
            return (Shipment)this.MemberwiseClone();
        }

        public abstract Shipment DeepCopy();

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }
        #endregion
    }
}