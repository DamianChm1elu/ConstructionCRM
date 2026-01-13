using ConstructionCRM.Models;
using System.Collections.Generic;

namespace ConstructionCRM.Repositories
{
    public interface IReportRepository
    {
        List<Report> GetAll();
        Report? GetById(int id);
        void Add(Report report);
        void Update(Report report);
        void Delete(int id);
    }
}
