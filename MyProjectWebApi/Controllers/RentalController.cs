using BLL;
using DTOs;
using Microsoft.AspNetCore.Mvc;

namespace MyProjectWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RentalController : ControllerBase
    {
        RentalBL rentalBL = new RentalBL();

        // GET: api/Rental
        [HttpGet]
        public ActionResult<IEnumerable<RentalDTO>> Get()
        {
            IEnumerable<RentalDTO> rentals = rentalBL.GetAllRentals();
            //מחזיר סטטוס 200 ("הכל תקין")
            return Ok(rentals);
        }

        // GET api/Rental/5
        [HttpGet("{id}")]
        public ActionResult<RentalDTO> Get(int id)
        {
            RentalDTO? rental = rentalBL.GetRentalById(id);
            if (rental == null)
            {
                //מחזיר סטטוס 404 ("לא נמצא")
                return NotFound();
            }
            return Ok(rental);
        }

        // POST api/Rental
        [HttpPost]
        public IActionResult Post([FromBody] RentalDTO newRental)
        {
            bool success = rentalBL.AddRental(newRental);
            if (!success)
            {
                //מחזיר סטטוס 400 ("הבקשה שגויה")
                return BadRequest();
            }
            return Ok();
        }

        // PUT api/Rental/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] RentalDTO updatedRental)
        {
            bool success = rentalBL.UpdateRental(id, updatedRental);
            if (!success)
            {
                return NotFound();
            }
            //מחזיר סטטוס 204 ("הפעולה הצליחה")
            return NoContent();
        }

        // DELETE api/Rental/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool success = rentalBL.DeleteRental(id);
            if (!success)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}