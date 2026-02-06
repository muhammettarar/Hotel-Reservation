using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer2.Abstract
{
    public interface IContactDal : IGenericDal<Contact>
    {
        int GetContactCount();

    }
}
