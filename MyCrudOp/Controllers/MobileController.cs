using System.Numerics;
using Microsoft.AspNetCore.Mvc;
using MyCrudOp.Models;
using MyCrudOp.Service;

namespace MyCrudOp.Controllers
{

    [ApiController]
    [Route("api/pqrs")]
    public class MobileController : ControllerBase
    {


        private readonly MobileService _mobileService;


        public MobileController (MobileService mobileService)
        {
            _mobileService = mobileService;
        }


        [HttpGet]

        public IActionResult GetAll()
        {
            return Ok(_mobileService.GetAllMobiles());

        }


        [HttpGet("{id}")]
        public IActionResult GetById (int id)
        {
            var mobile = _mobileService.GetMobileById(id);
            if (mobile == null) return NotFound();
            return Ok(mobile);
        }

        [HttpPost]

        public IActionResult Add(Mobile mobile)
        {
            _mobileService.AddMobile(mobile);
            return Ok(mobile);
        }


        [HttpPut("{id}")]


        public IActionResult update(Mobile mobile)
        {
            _mobileService.UpdateMobile(mobile);

            return Ok(mobile);
        }

    }
}
