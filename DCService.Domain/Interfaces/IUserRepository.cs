using DCService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DCService.Domain.Interfaces
{
    /// <summary>
    /// User data reposiroty interface for managing user entities if needed for spesifica functiron
    /// </summary>
    public interface IUserRepository :IRepository<User>
    {
        /// <summary>
        /// Get user by name
        /// </summary>
        /// <param name="name"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<IReadOnlyList<User?>> GetByUserNameAsync(string name, CancellationToken cancellationToken = default);

    }
}
