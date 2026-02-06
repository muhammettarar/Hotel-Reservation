using DataAccessLayer2.Abstract;
using DataAccessLayer2.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer2.Repositories
{
    public class GenericRepository<T> : IGenericDal<T> where T : class
    {
        private readonly MyContext _myContext;
        
        public GenericRepository(MyContext myContext)
        {
            _myContext = myContext;
        }

        public void Delete(T entity)
        {
            _myContext.Remove(entity);
            _myContext.SaveChanges();
        }

        public T GetById(int id)
        {
            return _myContext.Set<T>().Find(id);
        }

        public List<T> GetList()
        {
            return _myContext.Set<T>().ToList();
        }

        public void Insert(T entity)
        {
            _myContext.Add(entity);
            _myContext.SaveChanges();
        }

        public void Update(T entity)
        {
            _myContext.Update(entity);
            _myContext.SaveChanges();
        }
    }
}