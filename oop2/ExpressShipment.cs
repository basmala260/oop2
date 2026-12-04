using System;
using System.Collections.Generic;
using System.Text;

namespace oop2
{
    internal class ExpressShipment : Shipment
    {
        private decimal extrafee;
        public ExpressShipment(string? trackingCode, string? description,
            decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extra)
   : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (extra >= 0)
            {
                extrafee = extra;
            }
        }
       public decimal ExtraFee
        {
            get
            {
                return extrafee;
            }
            set
            {
                if (value >= 0)
                {
                    extrafee = value;
                }
            }
        }
       public  override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + extrafee;
            }
        }
    }
}
