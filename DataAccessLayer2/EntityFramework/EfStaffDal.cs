using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer2.Abstract;
using DataAccessLayer2.Concrete;
using DataAccessLayer2.Repositories;
using HotelProject.EntityLayer.Concrete;
namespace DataAccessLayer2.EntityFramework
{
    public class EfStaffDal : GenericRepository<Staff>, IStaffDal
    {
        public EfStaffDal(MyContext context) : base(context)
        {
        }

        public int GetStaffCount()
        {
            using var context = new MyContext();
            var value = context.Staffs.Count();
            return value;
        }

        public List<Staff> Last4Staff()
        {
            using var context = new MyContext();
            var values = context.Staffs.OrderByDescending(x=>x.StaffId).Take(2).ToList();
            return values;
        }
    }
}