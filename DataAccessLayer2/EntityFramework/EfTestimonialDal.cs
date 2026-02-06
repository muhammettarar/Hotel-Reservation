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
    public class EfTestimonialDal : GenericRepository<Testimonial>, ITestimonialDal
    {
        public EfTestimonialDal(MyContext context) : base(context)
        {
        }
    }
}
