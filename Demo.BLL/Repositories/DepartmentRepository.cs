using Demo.BLL.Interfaces;
using Demo.DAL.Contexts;
using Demo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Repositories
{
    public class DepartmentRepository :GenericRepository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(MVCAppDbContext mVCAppDbContext):base(mVCAppDbContext)
        {
            
        }



        //private readonly MVCAppDbContext _DbContext;

        //public DepartmentRepository(MVCAppDbContext mVCAppDbContext)
        //{
        //    _DbContext = mVCAppDbContext;
        //}
        //public int Add(Department department)
        //{
        //    var entityEntry = _DbContext.departments.Add(department);
        //    return _DbContext.SaveChanges();

        //}

        //public int Delete(Department department)
        //{
        //    _DbContext.departments.Remove(department);
        //    return _DbContext.SaveChanges();
        //}

        //public IEnumerable<Department> GetAll()
        //{
        //    var departments = _DbContext.departments.ToList();
        //    return departments;
        //}

        //public Department GetById(int id)
        //{
        //    var department = _DbContext.departments.Find(id);
        //    return department;
        //}

        //public int Update(Department department)
        //{
        //    _DbContext.departments.Update(department);
        //    return _DbContext.SaveChanges();
        //}
    }
}
