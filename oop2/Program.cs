using System.ComponentModel;

namespace oop2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question1_Theoretical
            /*1)
             * class:
             * reference type 
             * accept all access modifier(public,internal,private,protected)
             *support inheritance
             *===============================
             * struct:
             * value type
             * accept 3 access modifier(public,private,internal)
             * don't support inheritance
             *********************************************************
            /*2)
             * because classes store in heap:
             * larger memory than stack
             * in stack variable remove from memory when function end and 
             * object uses in more than one function
             * use inheritance in classes
             */
            #endregion
            //==============================================================
            #region question2_Thoretical
            /*
             * 1)parent:Shipment
             * 2)child:ExpressShipment
             * 3)trackingcode
             * 4)any update will happen in one object(base)not all objects
             *   reduce code 
             */
            #endregion

            #region main
            DeliveryCenter center = new DeliveryCenter();
            Console.Write("enter  center name");
            string centername = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(centername))
            {
                center.CenterName = centername;
            }
            //==============================================
              //code for first
                string? code;
                do
                {
                    Console.WriteLine("Tracking Code: ");
                    code = Console.ReadLine();
                } while (string.IsNullOrWhiteSpace(code));
            //************************************************
            // code for second
                string ? code2;
                do
            {
                Console.WriteLine("Tracking Code: ");
                code2 = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(code2));
            //************************************************
            // code for third
                string ? code3;
                do
            {
                Console.WriteLine("Tracking Code: ");
                code3= Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(code3));
            //************************************************
            string? description;
            do
            {
                Console.WriteLine("Description: ");
                description = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(description));
            //*******************************************************
            bool is_parsed;
            decimal weight;
            do
            {
                Console.WriteLine("Weight: ");
                is_parsed = decimal.TryParse(Console.ReadLine(), out weight);
            } while (!is_parsed || weight < 0);
            //*********************************************************
            decimal fee;
            bool parsed;
            do
            {
                Console.WriteLine("Delivery Fee: ");
                parsed = decimal.TryParse(Console.ReadLine(), out fee);
            } while (!parsed || fee < 0);
            //************************************************************
            Console.WriteLine("City: ");
            string city = Console.ReadLine();

            Console.WriteLine("Street: ");
            string street = Console.ReadLine();

            Console.WriteLine("building number: ");
            bool Numberparsed = int.TryParse(Console.ReadLine(), out int buildingnumber);

            DeliveryAddress dest = new DeliveryAddress(city, street, buildingnumber);
            //**************************************************************
            decimal express_fee;
            bool express_parsed;
            do
            {
                Console.WriteLine("express Fee: ");
                express_parsed = decimal.TryParse(Console.ReadLine(), out express_fee);
            } while (!express_parsed || express_fee < 0);
            //****************************************************************
            string country;
            do
            {
                Console.WriteLine("destination country: ");
                country = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(country));
            //*******************************************************************
            decimal custom_fee;
            bool inter_parsed;
            do
            {
                Console.WriteLine("customer Fee: ");
                inter_parsed = decimal.TryParse(Console.ReadLine(), out custom_fee);
            } while (!inter_parsed || custom_fee < 0);
            //***************************************************************************
            StandardShipment standard = new StandardShipment(code,description,weight,fee,dest);

            ExpressShipment express = new ExpressShipment(code2,description,weight,fee,dest,express_fee);

            InternationalShipment inter = new InternationalShipment(code3,description,weight,fee,dest,country,custom_fee);
            //============================================================================
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(inter);
            Console.WriteLine("before deletion");
            center.PrintAllShipments();
            //search
            Console.WriteLine(center["1"]);
            //delete
            center.RemoveShipment("1");
            Console.WriteLine("after deletion");
            center.PrintAllShipments();


            #endregion
        }
    }
}
