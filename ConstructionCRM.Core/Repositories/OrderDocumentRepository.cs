using System;
using System.Collections.Generic;
using System.Linq;
using ConstructionCRM.Data;
using ConstructionCRM.Models;
using Microsoft.EntityFrameworkCore;

namespace ConstructionCRM.Repositories
{
    public interface IOrderDocumentRepository
    {
        void Add(OrderDocument document);
        void Delete(int id);
        void Update(OrderDocument document);
        OrderDocument GetById(int id);
        List<OrderDocument> GetByOrderId(int orderId);
        List<OrderDocument> GetPending();
    }

    public class OrderDocumentRepository : IOrderDocumentRepository
    {
        public void Add(OrderDocument document)
        {
            using (var context = new ConstructionContext())
            {
                context.OrderDocuments.Add(document);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var context = new ConstructionContext())
            {
                var doc = context.OrderDocuments.Find(id);
                if (doc != null)
                {
                    context.OrderDocuments.Remove(doc);
                    context.SaveChanges();
                }
            }
        }

        public OrderDocument GetById(int id)
        {
            using (var context = new ConstructionContext())
            {
                return context.OrderDocuments.Find(id);
            }
        }

        public List<OrderDocument> GetByOrderId(int orderId)
        {
            using (var context = new ConstructionContext())
            {
                return context.OrderDocuments
                    .Where(d => d.OrderId == orderId)
                    .OrderByDescending(d => d.AddedDate)
                    .ToList();
            }
        }
        public void Update(OrderDocument document)
        {
            using (var context = new ConstructionContext())
            {
                context.OrderDocuments.Update(document);
                context.SaveChanges();
            }
        }

        public List<OrderDocument> GetPending()
        {
            using (var context = new ConstructionContext())
            {
                // We likely want Order and Customer details for context
                return context.OrderDocuments
                    .Include(d => d.Order)
                    .ThenInclude(o => o.Customer)
                    .Where(d => d.Status == DocumentStatus.Pending)
                    .OrderByDescending(d => d.AddedDate)
                    .ToList();
            }
        }
    }
}
