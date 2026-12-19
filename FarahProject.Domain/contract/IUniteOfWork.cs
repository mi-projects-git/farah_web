using FarahProject.Application.contracts.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.Domain.contract
{
    public interface IUniteWork
    {
        Task<int> SaveChangesAsync(CancellationToken ct = default);

        IRepository<TEntity> GetRepository<TEntity>() where TEntity : class;
    }
}
