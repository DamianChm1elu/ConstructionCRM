// ConstructionCRM.Services.TeamService.cs - STATELESS VERSION
using System;
using System.Collections.Generic;
using System.Linq;
using ConstructionCRM.Models;
using Microsoft.EntityFrameworkCore;

namespace ConstructionCRM.Services
{
    public class TeamService
    {
        // No caching fields
        private AuthService _authService;

        public TeamService()
        {
            _authService = new AuthService();
            // Optional: Check/Init samples once, or move to App Startup
            // InitializeSampleTeams(); // Better to do this in App Startup logic if needed
        }

        // Removed InitializeSampleTeams from here to avoid side effects on every instantiation if logic changed, 
        // but since we are refactoring to direct DB, we typically rely on DB content.

        // Pobierz pracowników terenowych (Montażyści + Pomiarowcy)
        public List<User> GetAvailableFieldStaff()
        {
            return _authService.GetFieldStaff();
        }

        // Pobierz pracowników NIE będących jeszcze w żadnej ekipie
        public List<User> GetStaffNotInTeam(int excludeTeamId = 0)
        {
            using (var context = new Data.ConstructionContext())
            {
                var userIdsInTeams = context.TeamMembers
                    .Where(tm => tm.TeamId != excludeTeamId)
                    .Select(tm => tm.UserId)
                    .Distinct()
                    .ToList();

                var allStaff = GetAvailableFieldStaff();
                return allStaff
                    .Where(u => !userIdsInTeams.Contains(u.Id))
                    .ToList();
            }
        }

        // Pobierz pracowników w konkretnej ekipie
        public List<User> GetStaffInTeam(int teamId)
        {
            using (var context = new Data.ConstructionContext())
            {
                var memberIds = context.TeamMembers
                    .Where(tm => tm.TeamId == teamId)
                    .Select(tm => tm.UserId)
                    .ToList();
                    
                return _authService.GetAllUsers()
                    .Where(u => memberIds.Contains(u.Id)) 
                    .ToList();
            }
        }

        public Team CreateTeam(string name, string description, int? teamLeaderId)
        {
            using (var context = new Data.ConstructionContext())
            {
                var team = new Team
                {
                    Name = name,
                    Description = description,
                    TeamLeaderId = teamLeaderId == 0 ? null : teamLeaderId,
                    CreatedDate = DateTime.Now,
                    IsActive = true
                };

                context.Teams.Add(team);
                context.SaveChanges();
                return team; // has ID now
            }
        }

        public bool AddTeamMember(int teamId, int userId, string role = "Montażysta")
        {
            using (var context = new Data.ConstructionContext())
            {
                if (context.TeamMembers.Any(tm => tm.TeamId == teamId && tm.UserId == userId))
                    return false;

                var user = context.Users.Find(userId);
                
                // Allow Installers AND Measurers
                bool isValidRole = user != null && (
                    user.Role == "Installer" || user.Role == "Montażysta" ||
                    user.Role == "Measurer" || user.Role == "Pomiarowiec");

                if (!isValidRole)
                    return false;

                // Adjust role based on User's primary role if needed, or stick to passed 'role'
                // For now, we often pass "Montażysta", but we might want to store their actual role.
                // Let's use the user's role if possible, or the passed one.
                string memberRole = user.Role == "Measurer" || user.Role == "Pomiarowiec" ? "Pomiarowiec" : "Montażysta";

                context.TeamMembers.Add(new TeamMember
                {
                    TeamId = teamId,
                    UserId = userId,
                    RoleInTeam = memberRole,
                    JoinedDate = DateTime.Now
                });
                context.SaveChanges();
                return true;
            }
        }

        public bool RemoveTeamMember(int teamId, int userId)
        {
            using (var context = new Data.ConstructionContext())
            {
                var tm = context.TeamMembers.FirstOrDefault(x => x.TeamId == teamId && x.UserId == userId);
                if (tm == null) return false;
                context.TeamMembers.Remove(tm);
                context.SaveChanges();
                return true;
            }
        }

        public List<Team> GetAllTeams()
        {
            using (var context = new Data.ConstructionContext())
            {
                 return context.Teams.Where(t => t.IsActive).ToList();
            }
        }

        public Team? GetTeam(int teamId)
        {
            using (var context = new Data.ConstructionContext())
            {
                return context.Teams.FirstOrDefault(t => t.Id == teamId && t.IsActive);
            }
        }

        public List<Team> GetTeamsByLeader(int teamLeaderId)
        {
            using (var context = new Data.ConstructionContext())
            {
                return context.Teams.Where(t => t.TeamLeaderId == teamLeaderId && t.IsActive).ToList();
            }
        }

        public List<User> GetTeamMembers(int teamId)
        {
            using (var context = new Data.ConstructionContext())
            {
                var memberIds = context.TeamMembers
                    .Where(tm => tm.TeamId == teamId)
                    .Select(tm => tm.UserId)
                    .ToList();
                
                // Get User objects efficiently (could also join in SQL, but reusing AuthService logic is fine for now)
                return _authService.GetAllUsers()
                    .Where(u => memberIds.Contains(u.Id))
                    .ToList();
            }
        }

        public List<TeamMember> GetDetailedTeamMembers(int teamId)
        {
            using (var context = new Data.ConstructionContext())
            {
                return context.TeamMembers.Where(tm => tm.TeamId == teamId).ToList();
            }
        }

        public bool IsUserInTeam(int userId, int teamId)
        {
            using (var context = new Data.ConstructionContext())
            {
                return context.TeamMembers.Any(tm => tm.TeamId == teamId && tm.UserId == userId);
            }
        }

        public bool DeactivateTeam(int teamId)
        {
             using (var context = new Data.ConstructionContext())
            {
                var team = context.Teams.Find(teamId);
                if (team == null) return false;
                team.IsActive = false;
                context.SaveChanges();
                return true;
            }
        }

        public bool UpdateTeam(int teamId, string name, string description, int? teamLeaderId)
        {
             using (var context = new Data.ConstructionContext())
            {
                var team = context.Teams.Find(teamId);
                if (team == null) return false;
                team.Name = name;
                team.Description = description;
                team.TeamLeaderId = teamLeaderId == 0 ? null : teamLeaderId;
                context.SaveChanges();
                return true;
            }
        }

        public List<Team> GetTeamsWithMembers()
        {
            using (var context = new Data.ConstructionContext())
            {
                // Eager load everything needed for the UI
                return context.Teams
                    .Include(t => t.TeamLeader)
                    .Include(t => t.Members)
                        .ThenInclude(tm => tm.User)
                    .Where(t => t.IsActive)
                    .ToList();
            }
        }

        public bool UpdateTeamMembers(int teamId, List<int> memberIds)
        {
            using (var context = new Data.ConstructionContext())
            {
                var currentMembers = context.TeamMembers.Where(tm => tm.TeamId == teamId).ToList();
                
                // Remove
                foreach (var current in currentMembers)
                {
                    if (!memberIds.Contains(current.UserId))
                    {
                        context.TeamMembers.Remove(current);
                    }
                }
                
                // Add
                foreach (var newUserId in memberIds)
                {
                    if (!currentMembers.Any(tm => tm.UserId == newUserId))
                    {
                         context.TeamMembers.Add(new TeamMember
                        {
                            TeamId = teamId,
                            UserId = newUserId,
                            RoleInTeam = "Montażysta",
                            JoinedDate = DateTime.Now
                        });
                    }
                }
                
                context.SaveChanges();
                return true;
            }
        }

        public List<Team> GetTeamsByMember(int userId)
        {
            using (var context = new Data.ConstructionContext())
            {
                var teamIds = context.TeamMembers
                    .Where(tm => tm.UserId == userId)
                    .Select(tm => tm.TeamId)
                    .ToList();
                return context.Teams.Where(t => teamIds.Contains(t.Id) && t.IsActive).ToList();
            }
        }
    }
}

