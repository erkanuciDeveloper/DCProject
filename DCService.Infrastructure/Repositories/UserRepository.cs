using DCService.Domain.Entities;
using DCService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DCService.Infrastructure.Repositories
{
    public class UserRepository : EfRepository<User>, IUserRepository
    {
        public UserRepository(DcServiceDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IReadOnlyList<User?>> GetByUserNameAsync(string name, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Array.Empty<User?>();

            var list = await _dbSet
                .Where(u => u.FirtName.Contains(name) || u.LastName.Contains(name) || u.Email.Contains(name))
                .ToListAsync(cancellationToken);

            return list.Select(u => (User?)u).ToList().AsReadOnly();
        }
    }
}
