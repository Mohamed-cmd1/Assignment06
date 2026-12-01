using Assinment06;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment06
{
    public class InternationalShipment : Shipment
    {
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
        private string destinationCountry;

        public string DestinationCountry
        {
            get {
                return destinationCountry;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }
        private decimal customsFee;

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value; // خزّن في الحقل، وليس CustomsFee
                else
                    Console.WriteLine("Invalid customs fee, value not changed.");
            }
        }
        public virtual decimal EstimatedCost
        {
            get { return CustomsFee + DeliveryFee + ((decimal)Weight * 5m); }
        }
        public override void PrintShipment()
        {
            base.PrintShipment();

            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
        }
    }
}
