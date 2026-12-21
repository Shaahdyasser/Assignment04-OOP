using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment04_OOP
{
    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get => _extraFee;
            set
            {
                if (value >= 0)
                    _extraFee = value;
            }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight,
                               decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost => BaseCost + ExtraFee;

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Extra Fee : {ExtraFee:0} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0} EGP");
        }

        public string GetTrackingStatus() => BuildStatus("Out for Delivery");

        public decimal CalculateInsurance() => EstimatedCost * 0.08m;
    }
}
