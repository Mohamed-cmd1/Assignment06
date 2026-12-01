using Assinment06;

namespace Assignment06
{
    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public decimal ExtraFee
        {
            get => _extraFee;
            set
            {
                if (value > 0)
                    _extraFee = value;
                else
                    Console.WriteLine("Invalid extra fee, value not changed.");
            }
        }
        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5m); }
        }
        public override void PrintShipment()
        {
            base.PrintShipment(); 
            Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
        }
    }
}