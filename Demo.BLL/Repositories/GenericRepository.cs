using Demo.BLL.Interfaces;
using Demo.DAL.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly MVCAppDbContext _mVCAppDbContext;

        public GenericRepository(MVCAppDbContext mVCAppDbContext)
        {
            _mVCAppDbContext = mVCAppDbContext;
        }
        //add delete update 
        public async Task AddAsync(T entity)
        {
            await _mVCAppDbContext.Set<T>().AddAsync(entity);
        }

        public void Delete(T entity)
        {
            _mVCAppDbContext.Set<T>().Remove(entity);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            //bad temporry solution till create specification pattern
            if (typeof(T).Name == "Employee")
            {
                return (IEnumerable<T>) await _mVCAppDbContext.employees.Include(e => e.Department).ToListAsync();
            }
            return await _mVCAppDbContext.Set<T>().ToListAsync();

        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _mVCAppDbContext.Set<T>().FindAsync(id);
        }

        public void Update(T entity)
        {
            _mVCAppDbContext.Set<T>().Update(entity);
        }
    }
}
