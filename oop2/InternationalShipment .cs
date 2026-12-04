using System;
using System.Collections.Generic;
using System.Text;

namespace oop2
{
    internal class InternationalShipment : Shipment
    {
        private string destinationcountry;
        private decimal customsfee;
        public InternationalShipment(string? trackingCode, string description,
     decimal weight, decimal deliveryFee, DeliveryAddress destination ,string country , decimal cusfee )
     : base(trackingCode, description, weight, deliveryFee, destination)
        {
            destinationcountry = country;
            customsfee = cusfee;
        }


        public string DestinationCountry
        {
            get
            {
                return destinationcountry;
            }
            set
            {
                if (!(string.IsNullOrWhiteSpace(value) || string.IsNullOrEmpty(value)))
                {
                    destinationcountry = value;
                }
            }
        }
        public decimal CustomsFee
        {
            get
            {
                return customsfee;
            }
            set
            {
                if(value >= 0)
                {
                    customsfee = value;
                }
            }
        }
        public override decimal EstimatedCost
        {
            get
            {
               return  DeliveryFee + (Weight * 5) +CustomsFee;
            }
        }
    }
}
