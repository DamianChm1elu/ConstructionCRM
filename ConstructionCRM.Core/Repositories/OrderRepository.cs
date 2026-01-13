using System;
using System.Collections.Generic;
using System.Linq;
using ConstructionCRM.Data;
using ConstructionCRM.Models;
using Microsoft.EntityFrameworkCore;

namespace ConstructionCRM.Repositories
{
    public interface IOrderRepository
    {
        void Add(Order order);
        void Update(Order order);
        void Delete(int id);
        Order GetById(int id);
        List<Order> GetAll();
        List<Order> GetByCustomerId(int customerId);
        List<Order> GetByStatus(OrderStatus status);
        string GenerateNextOrderNumber();
    }

    public class OrderRepository : IOrderRepository
    {
        public OrderRepository()
        {
        }

        public void Add(Order order)
        {
            using (var context = new ConstructionContext())
            {
                context.Orders.Add(order);
                context.SaveChanges();
            }
        }

        public void Update(Order order)
        {
            using (var context = new ConstructionContext())
            {
                var existingOrder = context.Orders
                    .Include(o => o.Windows)
                    .FirstOrDefault(o => o.Id == order.Id);

                if (existingOrder != null)
                {
                    // Update Order scalars
                    context.Entry(existingOrder).CurrentValues.SetValues(order);

                    // Update Windows Collection
                    
                    // 1. Delete removed windows
                    foreach (var existingWindow in existingOrder.Windows.ToList())
                    {
                        if (!order.Windows.Any(w => w.Id == existingWindow.Id && w.Id != 0))
                        {
                            context.OrderWindows.Remove(existingWindow);
                        }
                    }

                    // 2. Add or Update windows
                    foreach (var windowModel in order.Windows)
                    {
                        var existingWindow = existingOrder.Windows.FirstOrDefault(w => w.Id == windowModel.Id && w.Id != 0);
                        
                        if (existingWindow != null)
                        {
                            // Update existing
                            context.Entry(existingWindow).CurrentValues.SetValues(windowModel);
                        }
                        else
                        {
                            // Insert new (Id should be 0)
                            var newWindow = new OrderWindow
                            {
                                Name = windowModel.Name,
                                Width = windowModel.Width,
                                Height = windowModel.Height,
                                ProfileSystem = windowModel.ProfileSystem,
                                Color = windowModel.Color,
                                GlassType = windowModel.GlassType,
                                Quantity = windowModel.Quantity,
                                OrderId = existingOrder.Id
                            };
                            existingOrder.Windows.Add(newWindow);
                        }
                    }

                    context.SaveChanges();
                }
            }
        }

        public void Delete(int id)
        {
            using (var context = new ConstructionContext())
            {
                var order = context.Orders.Find(id);
                if (order != null)
                {
                    context.Orders.Remove(order);
                    context.SaveChanges();
                }
            }
        }

        public Order GetById(int id)
        {
            using (var context = new ConstructionContext())
            {
                return context.Orders
                    .Include(o => o.Items)
                        .ThenInclude(i => i.Item)
                    .Include(o => o.Windows)
                    .Include(o => o.Supplier)
                    .Include(o => o.Customer)
                    .FirstOrDefault(o => o.Id == id);
            }
        }

        public List<Order> GetAll()
        {
             using (var context = new ConstructionContext())
            {
                return context.Orders
                    .Include(o => o.Customer)
                    .Include(o => o.Windows)
                    .OrderByDescending(o => o.OrderDate)
                    .ToList();
            }
        }

        public List<Order> GetByCustomerId(int customerId)
        {
            using (var context = new ConstructionContext())
            {
                return context.Orders
                    .Include(o => o.Customer)
                    .Where(o => o.CustomerId == customerId)
                    .ToList();
            }
        }

        public List<Order> GetByStatus(OrderStatus status)
        {
            using (var context = new ConstructionContext())
            {
                return context.Orders
                    .Include(o => o.Customer)
                    .Where(o => o.Status == status)
                    .ToList();
            }
        }

        public string GenerateNextOrderNumber()
        {
            using (var context = new ConstructionContext())
            {
                var now = DateTime.Now;
                var monthPrefix = $"ORD/{now.Year}/{now.Month:D2}/";
                
                // Find latest order number matching pattern
                var lastOrder = context.Orders
                    .Where(o => o.OrderNumber.StartsWith(monthPrefix))
                    .OrderByDescending(o => o.OrderNumber)
                    .FirstOrDefault();

                if (lastOrder != null)
                {
                    var lastNumberSegment = lastOrder.OrderNumber.Substring(monthPrefix.Length);
                    if (int.TryParse(lastNumberSegment, out int lastSeq))
                    {
                        return $"{monthPrefix}{lastSeq + 1:D3}"; // e.g., 002
                    }
                }
                
                return $"{monthPrefix}001";
            }
        }
    }
}