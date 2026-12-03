using System;
using System.Collections.Generic;
using System.Text;

namespace roureTaskoop3
{
    internal class Shipment
    {
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;
        public string TrackingCode
        {
            get { return _trackingCode; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Tracking code cannot be empty.");
                _trackingCode = value;
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Description cannot be empty.");
                _description = value;
            }
        }

        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Weight must be greater than 0.");
                _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Delivery fee cannot be negative.");
                _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }
        public Shipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode; 
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }
        public Shipment(string trackingCode, string description, decimal weight,
            DeliveryAddress destination)
            : this(trackingCode, description, weight, 50m, destination)
        {
        }
        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee; 
        }
        protected void PrintBasicInfo()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
        }
        public virtual void PrintShipment()
        {
            PrintBasicInfo();
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
}