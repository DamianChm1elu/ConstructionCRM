using ConstructionCRM.Data;
using ConstructionCRM.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConstructionCRM.Repositories
{
    public interface IWorkLogRepository
    {
        Task<List<WorkLog>> GetByUserId(int userId, int month, int year);
        Task<WorkLog?> GetActiveLog(int userId); // Currently running log
        Task Add(WorkLog log);
        Task Update(WorkLog log);
        Task<List<PayrollSettlement>> GetSettlements(int userId);
        Task AddSettlement(PayrollSettlement settlement);
    }

    public class WorkLogRepository : IWorkLogRepository
    {
        private readonly ConstructionContext _context;

        public WorkLogRepository(ConstructionContext context)
        {
            _context = context;
        }

        public async Task<List<WorkLog>> GetByUserId(int userId, int month, int year)
        {
            return await _context.WorkLogs
                .Where(w => w.UserId == userId && w.StartTime.Month == month && w.StartTime.Year == year)
                .OrderByDescending(w => w.StartTime)
                .ToListAsync();
        }

        public async Task<WorkLog?> GetActiveLog(int userId)
        {
            return await _context.WorkLogs
                .Where(w => w.UserId == userId && w.EndTime == null)
                .OrderByDescending(w => w.StartTime)
                .FirstOrDefaultAsync();
        }

        public async Task Add(WorkLog log)
        {
             _context.WorkLogs.Add(log);
             await _context.SaveChangesAsync();
        }

        public async Task Update(WorkLog log)
        {
            _context.WorkLogs.Update(log);
            await _context.SaveChangesAsync();
        }

        public async Task<List<PayrollSettlement>> GetSettlements(int userId)
        {
            return await _context.PayrollSettlements
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.Year).ThenByDescending(p => p.Month)
                .ToListAsync();
        }

        public async Task AddSettlement(PayrollSettlement settlement)
        {
            _context.PayrollSettlements.Add(settlement);
            await _context.SaveChangesAsync();
        }
    }
}
