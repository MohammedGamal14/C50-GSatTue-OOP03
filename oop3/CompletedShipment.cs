using oop3;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop3
{
    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight,
                                 decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            Console.WriteLine();
            PrintBaseDetails();
            Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
        }
    }
}