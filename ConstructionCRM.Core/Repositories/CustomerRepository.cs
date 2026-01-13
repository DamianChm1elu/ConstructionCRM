using System;
using System.Collections.Generic;
using System.Linq;
using ConstructionCRM.Data;
using ConstructionCRM.Models;
using Microsoft.EntityFrameworkCore;

namespace ConstructionCRM.Repositories
{
    public interface ICustomerRepository
    {
        void Add(Customer customer);
        void Update(Customer customer);
        void Delete(int id);
        Customer GetById(int id);
        List<Customer> GetAll();
        List<Customer> Search(string term);
        string GenerateNextCustomerNumber();
    }

    public class CustomerRepository : ICustomerRepository
    {
        public CustomerRepository()
        {
        }

        public void Add(Customer customer)
        {
            using (var context = new ConstructionContext())
            {
                context.Customers.Add(customer);
                context.SaveChanges();
            }
        }

        public void Update(Customer customer)
        {
            using (var context = new ConstructionContext())
            {
                context.Customers.Update(customer);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var context = new ConstructionContext())
            {
                var customer = context.Customers.Find(id);
                if (customer != null)
                {
                    context.Customers.Remove(customer);
                    context.SaveChanges();
                }
            }
        }

        public Customer GetById(int id)
        {
            using (var context = new ConstructionContext())
            {
                return context.Customers.Include(c => c.Projects).FirstOrDefault(c => c.Id == id);
            }
        }

        public List<Customer> GetAll()
        {
            using (var context = new ConstructionContext())
            {
                return context.Customers.OrderByDescending(c => c.CreatedDate).ToList();
            }
        }
        public List<Customer> Search(string term)
        {
            using (var context = new ConstructionContext())
            {
                if (string.IsNullOrWhiteSpace(term)) return GetAll();
                
                return context.Customers
                    .Where(c => c.FirstName.Contains(term) || 
                                c.LastName.Contains(term) || 
                                c.CompanyName.Contains(term))
                    .ToList();
            }
        }

        public string GenerateNextCustomerNumber()
        {
            using (var context = new ConstructionContext())
            {
                var count = context.Customers.Count();
                return $"CUST-{count + 1:D4}"; // e.g. CUST-0001
            }
        }
    }
}