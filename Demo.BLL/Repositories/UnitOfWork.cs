using Demo.BLL.Interfaces;
using Demo.DAL.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MVCAppDbContext _mVCAppDbContext;


        public IDepartmentRepository DepartmentRepository { get; set; }
        public IEmployeeRepository EmployeeRepository { get; set; }

        public UnitOfWork(MVCAppDbContext mVCAppDbContext)//ask CLR for dbcontext instance (one time here in the app)
        {
            _mVCAppDbContext = mVCAppDbContext;
            DepartmentRepository = new DepartmentRepository(_mVCAppDbContext);
            EmployeeRepository = new EmployeeRepository(_mVCAppDbContext);
        }



        public async Task<int> CompleteAsync()
        {
            try
            {
                return await _mVCAppDbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ SaveChangesAsync failed: " + ex.Message);
                Console.WriteLine("🔍 Inner: " + ex.InnerException?.Message);
                throw;
            }
        }
        public void Dispose()
        {
            _mVCAppDbContext.Dispose();
        }




    }
}
