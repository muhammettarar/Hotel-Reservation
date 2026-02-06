using DataAccessLayer2.Abstract;
using DataAccessLayer2.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Concrete
{
    public abstract class AbstractManager<T> where T : class
    {
        private readonly IGenericDal<T> _genericDal;

        protected AbstractManager(IGenericDal<T> genericDal)
        {
            _genericDal = genericDal;
        }
        public List<T> ListGet()
        {
            return _genericDal.GetList();
        }
    }
}