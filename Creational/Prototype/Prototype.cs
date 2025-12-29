using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern.Creational
{
    public interface IProtoType<T>
    {
        T Clone();
    }
    public class Address
    {
        public string City { get; set; }
        public string Country { get; set; }
    }
    public class Employee : IProtoType<Employee>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Address Address { get; set; }

        public Employee Clone()
        {
            return new Employee()
            {
                Id = this.Id,
                Name = this.Name,
                Address = new Address
                {
                    City = this.Address.City,
                    Country = this.Address.Country
                }
            };
        }
    }
}
