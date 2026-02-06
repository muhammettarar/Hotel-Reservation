using BusinessLayer.Abstract;
using DataAccessLayer2.Abstract;
using HotelProject.EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Concrete
{
    public class SubscribeManager : ISubscribeService
    {
        private readonly ISubscribeDal _subscribedal;

        public SubscribeManager(ISubscribeDal subscribedal)
        {
            _subscribedal = subscribedal;
        }

        public void TDelete(Subscribe entity)
        {
            _subscribedal.Delete(entity);
        }

        public Subscribe TGetById(int id)
        {
            return _subscribedal.GetById(id);

        }

        public List<Subscribe> TGetList()
        {
            return _subscribedal.GetList();

        }

        public void TInsert(Subscribe entity)
        {
            _subscribedal.Insert(entity);

        }

        public void TUpdate(Subscribe entity)
        {
            _subscribedal.Update(entity);
        }





    }
}
