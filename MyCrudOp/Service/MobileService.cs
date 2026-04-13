using MyCrudOp.Models;
using MyCrudOp.Repository;

namespace MyCrudOp.Service
{
    public class MobileService { 
    
        private readonly IMobileRepository _mobileRepository;

        public MobileService(IMobileRepository mobileRepository) {
            _mobileRepository = mobileRepository;
        }

        public List<Mobile> GetAllMobiles() {
            return _mobileRepository.GetAll();
        }


        public Mobile GetMobileById(int id) {
            return _mobileRepository.GetById(id);
        }


        public void AddMobile(Mobile mobile) {
            _mobileRepository.Add(mobile);
        }


        public void UpdateMobile(Mobile mobile) {
            _mobileRepository.Update(mobile);
        }

        public void DeleteMobile(int id) {
            var mobile = _mobileRepository.GetById(id);
            if (mobile != null) {
                _mobileRepository.Delete(mobile);
            }
        }


        public void DeleteMobile(Mobile mobile) {
            _mobileRepository.Delete(mobile);
        }


    
    }
}
