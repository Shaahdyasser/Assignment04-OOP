using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment04_OOP
{
    public class DeliveryCenter
    {
        private readonly Shipment[] shipments = new Shipment[10];

        
        public Driver? Driver { get; set; }

        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= shipments.Length)
                    return null;
                return shipments[index];
            }
            set
            {
                if (index < 0 || index >= shipments.Length)
                    return;
                shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                foreach (Shipment s in shipments)
                {
                    if (s != null && s.TrackingCode == trackingCode)
                        return s;
                }
                return null;
            }
        }

        
        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

       
        public void PrintAllShipments()
        {
            foreach (Shipment s in shipments)
            {
                if (s == null) continue;
                s.PrintShipment();
                Console.WriteLine("");
            }
        }

       
        public void PrintTrackingStatuses()
        {
            foreach (Shipment s in shipments)
            {
                if (s is ITrackable t)
                    Console.WriteLine(t.GetTrackingStatus());
            }
        }

        public void PrintInsuranceValues(DeliveryReport report)
        {
            foreach (Shipment s in shipments)
            {
                if (s is IInsurable i)
                    report.PrintInsurance(i);
            }
        }
    }
}
