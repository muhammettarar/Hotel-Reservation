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
    public class EfContactDal : GenericRepository<Contact>, IContactDal
    {
        private readonly MyContext _myContext;
        public EfContactDal(MyContext myContext) : base(myContext)
        {
            _myContext = myContext;
        }

        public int GetContactCount()
        {
            return _myContext.Contacts.Count();
        }
    }
}
