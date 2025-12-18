using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Data.Entities;
using static TaskManagement.Data.IRepositories.IRepositoy;

namespace TaskManagement.Data.IRepositories
{
    public interface IProjectRepository : IRepository<Project>
    {
        // Example: additional method
        Task<IEnumerable<Project>> GetActiveProjectsAsync();
    }
}

   
