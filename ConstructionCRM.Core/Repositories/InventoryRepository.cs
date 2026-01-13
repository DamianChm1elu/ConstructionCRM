using System;
using System.Collections.Generic;
using System.Linq;
using ConstructionCRM.Data;
using ConstructionCRM.Models;

namespace ConstructionCRM.Repositories
{
    public interface IInventoryRepository
    {
        void Add(InventoryItem item);
        void Update(InventoryItem item);
        void Delete(int id);
        InventoryItem GetById(int id);
        List<InventoryItem> GetAll();
        List<InventoryItem> GetLowStockItems();
        List<InventoryItem> GetByCategory(string category);
        List<InventoryItem> Search(string searchTerm);
        bool AdjustStock(int itemId, decimal quantityChange, string reason, int? userId = null);
    }

    public class InventoryRepository : IInventoryRepository
    {
        public InventoryRepository()
        {
        }

        public void Add(InventoryItem item)
        {
            using (var context = new ConstructionContext())
            {
                context.InventoryItems.Add(item);
                context.SaveChanges();
            }
        }

        public void Update(InventoryItem item)
        {
            using (var context = new ConstructionContext())
            {
                context.InventoryItems.Update(item);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var context = new ConstructionContext())
            {
                var item = context.InventoryItems.Find(id);
                if (item != null)
                {
                    item.IsActive = false; // Soft delete
                    context.SaveChanges();
                }
            }
        }

        public InventoryItem GetById(int id)
        {
            using (var context = new ConstructionContext())
            {
                return context.InventoryItems.Find(id);
            }
        }

        public List<InventoryItem> GetAll()
        {
            using (var context = new ConstructionContext())
            {
                return context.InventoryItems.Where(i => i.IsActive).ToList();
            }
        }

        public List<InventoryItem> GetLowStockItems()
        {
            using (var context = new ConstructionContext())
            {
                return context.InventoryItems
                    .Where(i => i.IsActive && i.Quantity <= i.MinQuantity)
                    .ToList();
            }
        }

        public List<InventoryItem> GetByCategory(string category)
        {
            using (var context = new ConstructionContext())
            {
                return context.InventoryItems
                    .Where(i => i.IsActive && i.Category == category)
                    .ToList();
            }
        }

        public List<InventoryItem> Search(string searchTerm)
        {
            using (var context = new ConstructionContext())
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                    return GetAll();

                return context.InventoryItems
                    .Where(i => i.IsActive && 
                        (i.Name.Contains(searchTerm) || 
                         i.SKU.Contains(searchTerm) ||
                         i.Supplier.Contains(searchTerm)))
                    .ToList();
            }
        }

        public bool AdjustStock(int itemId, decimal quantityChange, string reason, int? userId = null)
        {
            using (var context = new ConstructionContext())
            {
                using (var transaction = context.Database.BeginTransaction())
                {
                    try
                    {
                        var item = context.InventoryItems.Find(itemId);
                        if (item == null) return false;

                        decimal newQuantity = item.Quantity + quantityChange;
                        if (newQuantity < 0) return false;

                        item.Quantity = newQuantity;
                        item.LastUpdated = DateTime.Now;

                        // Rejestracja transakcji
                        var stockTransaction = new StockTransaction
                        {
                            ItemId = itemId,
                            Quantity = quantityChange,
                            TransactionType = quantityChange > 0 ? "In" : "Out",
                            Reference = reason,
                            TransactionDate = DateTime.Now,
                            Notes = reason,
                            PerformedById = userId
                        };
                        context.StockTransactions.Add(stockTransaction);

                        context.SaveChanges();
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw; // Let the UI handle the error message
                    }
                }
            }
        }
    }
}