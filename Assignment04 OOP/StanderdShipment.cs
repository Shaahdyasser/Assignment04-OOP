using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment04_OOP
{
    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode)
            : base(trackingCode) { }

        public StandardShipment(string trackingCode, string description, decimal weight,
                                decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination) 
        { 
        }

        public override decimal EstimatedCost => BaseCost;

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description : {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0} EGP");
        }

        public string GetTrackingStatus() => BuildStatus("Ready");

        public decimal CalculateInsurance() => EstimatedCost * 0.05m;
    }
}
