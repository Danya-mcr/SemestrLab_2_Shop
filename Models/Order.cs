using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Order : IPrimary
    {
        public Guid Id { get; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public string Region { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string promoCode { get; set; }

        public Order(string firstName, string lastName, string city, string address, string region, string postalCode, string country, string phone, string email, string promoCode)
        {
            Id = Guid.NewGuid();
            this.firstName = firstName;
            this.lastName = lastName;
            City = city;
            Address = address;
            Region = region;
            PostalCode = postalCode;
            Country = country;
            Phone = phone;
            Email = email;
            this.promoCode = promoCode;
        }
    }
}
