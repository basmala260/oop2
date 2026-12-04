using System;
using System.Collections.Generic;
using System.Text;

namespace oop2
{
    internal class Shipment
    {
        #region private fields
        private string? trackingcode;
        private string? description;
        private decimal weight;
        private decimal deliveryfee;
        private DeliveryAddress destination;

        #endregion


        #region constructor
        /* Each constructor must initialize the object with valid data:
             * validation in main method(before passing value to constructor)
        */
        public Shipment(string? code)
        {
            trackingcode = code;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            destination = default;

        }
        //===================================
        public Shipment(string? trackingCode, string? description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            this.trackingcode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;

        }
        //==============================
        #endregion


        #region property
        //====================TrackingCode================
        public string? TrackingCode
        {
            get
            {
                return trackingcode;
            }
        }
        //====================Description===================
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
        //===================weight=======================
        public decimal Weight
        {
            get
            {
                return weight;
            }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }

        //==================DeliveryFee==================
        public decimal DeliveryFee
        {
            get { return deliveryfee; }
            private set
            {
                if (value > 0)
                    deliveryfee = value;
            }
        }
        //==============destination===============
        public DeliveryAddress Destination
        {
            get
            {
                return destination;
            }
            set
            {
                destination = value;
            }
        }
        //=============estimatedcost=================
        public virtual decimal EstimatedCost
        {

            get { return DeliveryFee + (Weight * 5); }
        }
        #endregion

        #region method
        public decimal UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                deliveryfee = newFee;
            }
            return deliveryfee;
        }

        public void PrintShipment()
        {
            Console.WriteLine($" trackingcode is: {trackingcode}");
            Console.WriteLine($" description is: {description}");
            Console.WriteLine($" weight is: {weight}");
            Console.WriteLine($" deliveryfee is: {deliveryfee}");
            Console.WriteLine($" destination is: {destination}");
            Console.WriteLine($"cost is :{EstimatedCost}");
        }
        #endregion


    }
}
