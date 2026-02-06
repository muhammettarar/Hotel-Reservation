using DataAccessLayer2.Abstract;
using DataAccessLayer2.Concrete;
using DataAccessLayer2.Repositories;
using EntityLayer.Concrete;
using HotelProject.EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer2.EntityFramework
{
    public class EfAboutDal : GenericRepository<About>, IAboutDal
    {
        public EfAboutDal(MyContext myContext) : base(myContext)
        {
        }
    }
}
