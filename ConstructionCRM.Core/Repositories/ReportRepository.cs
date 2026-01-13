using ConstructionCRM.Data;
using ConstructionCRM.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace ConstructionCRM.Repositories
{
    public class ReportRepository : IReportRepository
    {
        private readonly ConstructionContext _context;

        public ReportRepository(ConstructionContext context)
        {
            _context = context;
        }

        public List<Report> GetAll()
        {
            return _context.Reports.Include(r => r.GeneratedBy).ToList();
        }

        public Report? GetById(int id)
        {
            return _context.Reports.Include(r => r.GeneratedBy).FirstOrDefault(r => r.Id == id);
        }

        public void Add(Report report)
        {
            _context.Reports.Add(report);
            _context.SaveChanges();
        }

        public void Update(Report report)
        {
            _context.Reports.Update(report);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var report = _context.Reports.Find(id);
            if (report != null)
            {
                _context.Reports.Remove(report);
                _context.SaveChanges();
            }
        }
    }
}
