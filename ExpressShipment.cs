using System;
using System.Collections.Generic;
using System.Text;
namespace roureTaskoop3
{

       internal class ExpressShipment : Shipment
    {
            private decimal _extraFee;

            public decimal ExtraFee
            {
                get { return _extraFee; }
                set
                {
                    if (value < 0)
                        throw new ArgumentException("Extra fee must be greater than or equal to 0.");
                    _extraFee = value;
                }
            }

            public ExpressShipment(string trackingCode, string description, decimal weight,
                decimal deliveryFee, DeliveryAddress destination,
                decimal extraFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                ExtraFee = extraFee;
            }
            public override decimal EstimatedCost
            {
                get { return base.EstimatedCost + ExtraFee; }
            }

            public override void PrintShipment()
            {
                Console.WriteLine("Express Shipment");
                Console.WriteLine();
                PrintBasicInfo();
                Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
                Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            }
        }
    }


