using System;
using System.Collections.Generic;
using System.Text;

namespace oop2
{
    internal class DeliveryCenter
    {
        private Shipment?[] shipments = new Shipment?[20];
        private string centername { get; set; }

        public string CenterName
        {
            get
            {
                return centername;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    centername = value;
                }
            }
        }

        public Shipment? this[int index]
        {
            get
            {
                if (index < 0 || index >= shipments.Length)
                {
                    return null;
                }
                return shipments[index];
            }

            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }

        public Shipment? this[string? trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i]?.TrackingCode != null && shipments[i]?.TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }
                return null;
            }
        }

        public bool AddShipment(Shipment? shipment)
        {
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

        public bool RemoveShipment(string? trackingcode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i]?.TrackingCode != null && shipments[i]?.TrackingCode == trackingcode)
                {
                    shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    Console.WriteLine(shipments[i]?.TrackingCode);
                }

            }
        }
    }
    }
      


 

   
