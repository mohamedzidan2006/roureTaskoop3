using System;
using System.Collections.Generic;
using System.Text;

namespace roureTaskoop3
{
    internal struct DeliveryAddress
    {
        public string City;
        public string Street;

        public DeliveryAddress(string city, string street)
        {
            City = city;
            Street = street;
        }
    }
}
