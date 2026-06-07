using GYM_MVC01.Models;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace GymManagment.DAL.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        // Get All Plans
        Task<IEnumerable<Plan>> GetAllAsync(bool tracking = false, CancellationToken ct = default);

        // Get Plan By Id
        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);

        // Add Plan
        Task<int> AddAsync(Plan plan, CancellationToken ct = default);

        // Update Plan
        Task<int> UpdateAsync(Plan plan, CancellationToken ct = default);

        // Delete Plan
        Task<int> DeleteAsync(Plan plan, CancellationToken ct = default);
    }
}
 

