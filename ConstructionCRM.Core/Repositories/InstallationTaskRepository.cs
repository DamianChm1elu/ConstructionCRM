using System;
using System.Collections.Generic;
using System.Linq;
using ConstructionCRM.Data;
using ConstructionCRM.Models;
using Microsoft.EntityFrameworkCore;

namespace ConstructionCRM.Repositories
{
    public interface IInstallationTaskRepository
    {
        void Add(InstallationTask task);
        void Update(InstallationTask task);
        void Delete(int id);
        InstallationTask GetById(int id);
        List<InstallationTask> GetAll();
        List<InstallationTask> GetByDate(DateTime date);
        List<InstallationTask> GetByTeam(int teamId);
    }

    public class InstallationTaskRepository : IInstallationTaskRepository
    {
        public void Add(InstallationTask task)
        {
            using (var context = new ConstructionContext())
            {
                context.InstallationTasks.Add(task);
                context.SaveChanges();
            }
        }

        public void Update(InstallationTask task)
        {
            using (var context = new ConstructionContext())
            {
                context.InstallationTasks.Update(task);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var context = new ConstructionContext())
            {
                var task = context.InstallationTasks.Find(id);
                if (task != null)
                {
                    context.InstallationTasks.Remove(task);
                    context.SaveChanges();
                }
            }
        }

        public InstallationTask GetById(int id)
        {
            using (var context = new ConstructionContext())
            {
                return context.InstallationTasks
                    .Include(t => t.AssignedTeam)
                    .Include(t => t.Order).ThenInclude(o => o.Customer)
                    .Include(t => t.WindowItems)
                    .Include(t => t.MeasurementPerson) 
                    .FirstOrDefault(t => t.Id == id);
            }
        }

        public List<InstallationTask> GetAll()
        {
            using (var context = new ConstructionContext())
            {
                return context.InstallationTasks
                    .Include(t => t.AssignedTeam)
                    .Include(t => t.Order).ThenInclude(o => o.Customer)
                    .Include(t => t.WindowItems)
                    .OrderBy(t => t.Deadline)
                    .ToList();
            }
        }

        public List<InstallationTask> GetByDate(DateTime date)
        {
            using (var context = new ConstructionContext())
            {
                // Compare Date part only
                var target = date.Date;
                return context.InstallationTasks
                    .Include(t => t.AssignedTeam)
                    .Include(t => t.Order).ThenInclude(o => o.Customer)
                    .Include(t => t.WindowItems)
                    .Where(t => t.Deadline != null && t.Deadline.Value.Date == target)
                    .OrderBy(t => t.Deadline)
                    .ToList();
            }
        }

        public List<InstallationTask> GetByTeam(int teamId)
        {
            using (var context = new ConstructionContext())
            {
                return context.InstallationTasks
                    .Include(t => t.AssignedTeam)
                    .Include(t => t.Order).ThenInclude(o => o.Customer)
                    .Include(t => t.WindowItems)
                    .Where(t => t.TeamId == teamId)
                    .OrderBy(t => t.Deadline)
                    .ToList();
            }
        }
    }
}
