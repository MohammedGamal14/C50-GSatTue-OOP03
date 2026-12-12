using oop3;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop3
{
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight,
                                             decimal deliveryFee, DeliveryAddress destination,
                                             string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination,
                   destinationCountry, customsFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority Customs Report: " + TrackingCode + " -> " + DestinationCountry
                              + ", Customs Fee: " + CustomsFee + " EGP (fast-track)");
        }
    }
}