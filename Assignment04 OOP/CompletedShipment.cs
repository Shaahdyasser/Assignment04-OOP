using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment04_OOP
{
    public sealed class CompletedShipment : Shipment, ITrackable, IInsurable
    {
        public CompletedShipment(string trackingCode, string description, decimal weight,
                                 decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination) { }

        public override decimal EstimatedCost => BaseCost;

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description : {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0} EGP");
        }

        public string GetTrackingStatus() => BuildStatus("Delivered");

        public decimal CalculateInsurance() => 0m;
    }
}
