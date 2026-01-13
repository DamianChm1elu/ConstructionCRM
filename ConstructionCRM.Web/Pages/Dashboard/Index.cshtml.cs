using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ConstructionCRM.Data;
using ConstructionCRM.Models;
using System.Collections.Generic;
using System.Security.Claims;
using System.Linq;
using System.Threading.Tasks;

namespace ConstructionCRM.Web.Pages.Dashboard
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ConstructionContext _context;

        public IndexModel(ConstructionContext context)
        {
            _context = context;
        }

        public IList<Order> MyOrders { get; set; } = new List<Order>();
        public Customer Customer { get; set; }

        public async Task OnGetAsync()
        {
            var customerIdClaim = User.Claims.FirstOrDefault(c => c.Type == "CustomerId");
            if (customerIdClaim != null && int.TryParse(customerIdClaim.Value, out int customerId))
            {
                Customer = await _context.Customers.FindAsync(customerId);

                MyOrders = await _context.Orders
                    //.Include(o => o.Items) // Items mogą wymagać dodatkowych linków, na razie lista zamówień
                    .Where(o => o.CustomerId == customerId)
                    .OrderByDescending(o => o.OrderDate)
                    .ToListAsync();
                
                // Sync Dates from Schedule
                var orderIds = MyOrders.Select(o => o.Id).ToList();
                var tasks = await _context.InstallationTasks
                    .Where(t => t.OrderId.HasValue && orderIds.Contains(t.OrderId.Value))
                    .ToListAsync();
                
                var taskIds = tasks.Select(t => t.Id).ToList();
                var schedules = await _context.Schedules
                    .Where(s => s.TaskId.HasValue && taskIds.Contains(s.TaskId.Value))
                    .ToListAsync();

                foreach (var order in MyOrders)
                {
                    var task = tasks.FirstOrDefault(t => t.OrderId == order.Id);
                    if (task != null)
                    {
                        var schedule = schedules.FirstOrDefault(s => s.TaskId == task.Id);
                        if (schedule != null)
                        {
                            order.InstallationDate = schedule.StartDate;
                            if (order.Status != OrderStatus.Completed && order.Status != OrderStatus.Cancelled)
                            {
                                order.Status = OrderStatus.InstallationScheduled;
                            }
                        }
                        else if (task.Deadline.HasValue) // Fallback to deadline if not scheduled
                        {
                             order.InstallationDate = task.Deadline;
                        }
                    }
                }
            }
        }

        public string GetStatusColor(OrderStatus status)
        {
            return status switch
            {
                OrderStatus.New => "bg-secondary",
                OrderStatus.MeasurementScheduled => "bg-info text-dark",
                OrderStatus.InProduction => "bg-warning text-dark",
                OrderStatus.ReadyForInstallation => "bg-primary",
                OrderStatus.InstallationScheduled => "bg-purple",
                OrderStatus.Completed => "bg-success",
                OrderStatus.Cancelled => "bg-danger",
                _ => "bg-secondary"
            };
        }
        
        public string GetStatusLabel(OrderStatus status)
        {
             return status switch
            {
                OrderStatus.New => "Nowe",
                OrderStatus.MeasurementScheduled => "Umówiono pomiar",
                OrderStatus.InProduction => "W produkcji",
                OrderStatus.ReadyForInstallation => "Gotowe do montażu",
                OrderStatus.InstallationScheduled => "Umówiono montaż",
                OrderStatus.Completed => "Zakończone",
                OrderStatus.Cancelled => "Anulowane",
                _ => status.ToString()
            };
        }
    }
}
