using System;
using System.Collections.Generic;
using System.Text;

namespace roureTaskoop3
{
    class DeliveryCenter
    {
        private const int MaxShipments = 20;
        private Shipment[] _shipments = new Shipment[MaxShipments];
        private int _count = 0;  

        public string CenterName { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }
        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    return null;
                return _shipments[index];
            }
        }

        // ---------- Indexer 2: بالـ Tracking Code ----------
        public Shipment this[string trackingCode]
        {
            get
            {
                int position = FindIndex(trackingCode);
                if (position == -1)
                    return null;
                return _shipments[position];
            }
        }
        private int FindIndex(string trackingCode)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_shipments[i].TrackingCode == trackingCode)
                    return i;
            }
            return -1;
        }
        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || _count >= MaxShipments)
                return false;

            _shipments[_count] = shipment;
            _count++;
            return true;
        }
        public bool RemoveShipment(string trackingCode)
        {
            int position = FindIndex(trackingCode);
            if (position == -1)
                return false;
            for (int i = position; i < _count - 1; i++)
            {
                _shipments[i] = _shipments[i + 1];
            }

            _shipments[_count - 1] = null;
            _count--;
            return true;
        }
        public void PrintAllShipments()
        {
            for (int i = 0; i < _count; i++)
            {
                _shipments[i].PrintShipment();
                Console.WriteLine();
                Console.WriteLine("----------------------------------------");
                Console.WriteLine();
            }
        }
    }
}

