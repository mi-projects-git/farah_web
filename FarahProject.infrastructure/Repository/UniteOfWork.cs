using FarahProject.Application.contracts.Repository;
using FarahProject.Domain.contract;
using FarahProject.infrastructure.Data.DBContext;
using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.infrastructure.Repository
{
    public class UniteOfWork(ApplicationDBContext context) : IUniteWork
    {
        private readonly Dictionary<string, object> _Repos = [];
        public IRepository<TEntity> GetRepository<TEntity>() where TEntity : class
        {
            var nameOfObject = typeof(TEntity).Name;
            if(_Repos.TryGetValue(nameOfObject, out object OldRepos))
            {
               return (IRepository<TEntity>)OldRepos;
            }
            else
            {
               var newRepos =new GenericRepository<TEntity>(context);
               _Repos[nameOfObject] = newRepos;
               return newRepos;
            }
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return await context.SaveChangesAsync(ct);
        }
    }
}
