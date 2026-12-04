using System;
using System.Collections.Generic;
using System.Text;

namespace oop2
{
    internal struct DeliveryAddress
    {
        //fields
        private string city;
        private string street;
        private int buildingNumber;

        //constructor
        public DeliveryAddress(string cit, string str, int number)
        {
            city = cit;
            street = str;
            buildingNumber = number;
        }

        //GetFullAddress()
        public string GetFullAddress()
        {
            return $"city:{city}  street{street} buildingnumber: {buildingNumber}";
        }

        //return city
        public string ReturnCity()
        {
            return city;
        }

        public void setCity(string city)
        {
            this.city = city;
        }


    }
}

