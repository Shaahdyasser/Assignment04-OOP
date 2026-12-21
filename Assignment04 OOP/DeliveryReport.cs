using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment04_OOP
{
    public class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public void PrintInsurance(IInsurable shipment)
        {
            string name;
            if (shipment is StandardShipment)
                name = "Standard Shipment";
            else if (shipment is ExpressShipment)
                name = "Express Shipment";
            else
                name = "Shipment";
            Console.WriteLine($"{name} Insurance : {shipment.CalculateInsurance():F2} EGP");
        }
    }
}
