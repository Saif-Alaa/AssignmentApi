using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Dtos;
using WebApplication1.InterFaces;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuestController : ControllerBase
    {
        private readonly IGuest _guest;
        public GuestController(IGuest guest)
        {
            _guest = guest;
        }


        [HttpGet]
        public IActionResult GetAll()
        {
            var r = _guest.GettGuest();
            return Ok(r);
        }

        [HttpPost]
        public IActionResult Add(CreateGuestDto createGuestDto)
        {
            _guest.addGuest(createGuestDto);
            return Created();
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var r = _guest.Delete(id);
            if (r == false) return NotFound();

            return NoContent();
        }

        [HttpPut]
        public IActionResult Update(int id , PutGuestDto putGuestDto)
        {
            var r = _guest.PutGuest(id , putGuestDto);
            if (r == false) return NotFound();

            return NoContent();
        }
    }
}
