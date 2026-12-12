using oop3;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop3
{
    public class DeliveryCenter
    {
        private const int MaxShipments = 20;

        private Shipment?[] shipments = new Shipment?[MaxShipments];
        private int shipmentCount = 0;
        private string centerName = "Unknown";

        public string CenterName
        {
            get { return centerName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    centerName = value;
                }
            }
        }

        public Driver? Driver { get; set; }

        public Shipment? this[int index]
        {
            get
            {
                if (index < 0 || index >= shipmentCount)
                {
                    return default;
                }
                return shipments[index];
            }
            set
            {
                if (value != null && index >= 0 && index < shipmentCount)
                {
                    shipments[index] = value;
                }
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                int foundIndex = FindIndex(trackingCode);
                if (foundIndex == -1)
                {
                    return default;
                }
                return shipments[foundIndex];
            }
        }

        public bool AddShipment(Shipment newShipment)
        {
            if (shipmentCount >= MaxShipments)
            {
                return false;
            }

            shipments[shipmentCount] = newShipment;
            shipmentCount++;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            int foundIndex = FindIndex(trackingCode);
            if (foundIndex == -1)
            {
                return false;
            }

            for (int currentIndex = foundIndex; currentIndex < shipmentCount - 1; currentIndex++)
            {
                shipments[currentIndex] = shipments[currentIndex + 1];
            }

            shipmentCount--;
            shipments[shipmentCount] = null;
            return true;
        }

        public void PrintAllShipments()
        {
            if (shipmentCount == 0)
            {
                Console.WriteLine("No shipments.");
                return;
            }

            for (int currentIndex = 0; currentIndex < shipmentCount; currentIndex++)
            {
                shipments[currentIndex]!.PrintShipment();
                Console.WriteLine();
                Console.WriteLine("------------------------------------------");
                Console.WriteLine();
            }
        }

        private int FindIndex(string trackingCode)
        {
            for (int currentIndex = 0; currentIndex < shipmentCount; currentIndex++)
            {
                if (shipments[currentIndex]!.TrackingCode == trackingCode)
                {
                    return currentIndex;
                }
            }
            return -1;
        }
    }
}