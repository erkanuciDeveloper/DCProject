using System;
using System.Collections.Generic;
using System.Text;

namespace DCService.Domain.Interfaces
{
    /// <summary>
    /// Transaction managment can be add more transaction function
    /// </summary>
    public interface IUnitOfWork: IDisposable
    {
        // Transaction Management
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task<bool> SaveEntitiesAsync(CancellationToken cancellationToken = default);
    }
}
