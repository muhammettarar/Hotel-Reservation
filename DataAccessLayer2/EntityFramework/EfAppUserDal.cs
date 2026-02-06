using DataAccessLayer2.Abstract;
using DataAccessLayer2.Concrete;
using DataAccessLayer2.Repositories;
using EntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer2.EntityFramework
{
    public class EfAppUserDal : GenericRepository<AppUser>, IAppUserDal
    {
        private readonly MyContext _myContext;
        public EfAppUserDal(MyContext myContext) : base(myContext)
        {
            _myContext = myContext;
        }

        public List<AppUser> UserListWithWorkLocation()
        {
            return _myContext.Users.Include(x => x.WorkLocation).ToList();
        }

        public List<AppUser> UsersListWithWorkLocations()
        {
            return _myContext.Users.Include(x => x.WorkLocation).ToList();
        }
    }
}