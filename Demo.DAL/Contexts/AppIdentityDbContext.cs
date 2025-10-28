using Demo.DAL.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Contexts
{
    public class AppIdentityDbContext : IdentityDbContext<AppUser>
    {
        //1 Identity_injection
        public AppIdentityDbContext(DbContextOptions<AppIdentityDbContext> options) : base(options) { }


    }

}
