using BL;
using Entities;
using Microsoft.AspNetCore.Mvc;

namespace MyProjectWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RentalController : ControllerBase
    {
        private readonly RentalBL rentalBL = new RentalBL();

        // GET: api/Rental
        [HttpGet]
        public ActionResult<IEnumerable<Rental>> Get()
        {
            List<Rental> rentals = rentalBL.GetAll();
            if (rentals == null)
            {
                //מחזיר סטטוס 500 ("שגיאת שרת")
                return StatusCode(500);
            }
            //מחזיר סטטוס 200 ("הכל תקין")
            return Ok(rentals);
        }

        // GET api/Rental/5
        [HttpGet("{id}")]
        public ActionResult<Rental> Get(int id)
        {
            Rental rental = rentalBL.GetById(id);
            if (rental == null)
            {
                //מחזיר סטטוס 404 ("לא נמצא")
                return NotFound();
            }
            return Ok(rental);
        }

        // POST api/Rental
        [HttpPost]
        public ActionResult<Rental> Post([FromBody] Rental newRental)
        {
            Rental created = rentalBL.Add(newRental);
            if (created == null)
            {
                //מחזיר סטטוס 400 ("הבקשה שגויה")
                return BadRequest();
            }
            return Ok(created);
        }

        // PUT api/Rental/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Rental updatedRental)
        {
            bool success = rentalBL.Update(id, updatedRental);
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
            bool success = rentalBL.Delete(id);
            if (!success)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}