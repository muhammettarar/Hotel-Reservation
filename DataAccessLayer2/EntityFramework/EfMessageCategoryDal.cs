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
    public class EfMessageCategoryDal : GenericRepository<MessageCategory>, IMessageCategoryDal
    {
        public EfMessageCategoryDal(MyContext myContext) : base(myContext)
        {
        }
    }
}