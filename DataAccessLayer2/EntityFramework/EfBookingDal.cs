using DataAccessLayer2.Abstract;
using DataAccessLayer2.Concrete;
using DataAccessLayer2.Repositories;
using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer2.EntityFramework
{
    public class EfBookingDal : GenericRepository<Booking>, IBookingDal
    {
        private readonly MyContext _myContext;
        public EfBookingDal(MyContext myContext) : base(myContext)
        {
            _myContext = myContext;
        }

        public void BookingStatusChanceApproved(Booking booking)
        {
            var values = _myContext.Bookings.Where(x => x.BookingId == booking.BookingId).FirstOrDefault();
            values.Status = booking.Status; //Burada Niçin Onaylandı Yazdırmadık, Çünkü farklı değerler gelebilir.
            _myContext.SaveChanges();
        }

        public int GetBookingCount()
        {
            return _myContext.Bookings.Count();
        }
    }
}