using BL;
using Entities;
using Microsoft.AspNetCore.Mvc;

namespace MyProjectWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentController : ControllerBase
    {
        private readonly EquipmentBL equipmentBL = new EquipmentBL();

        // GET: api/Equipment
        [HttpGet]
        public ActionResult<IEnumerable<Equipment>> Get()
        {
            List<Equipment> equipments = equipmentBL.GetAll();
            if (equipments == null)
            {
                //מחזיר סטטוס 500 ("שגיאת שרת")
                return StatusCode(500);
            }
            //מחזיר סטטוס 200 ("הכל תקין")
            return Ok(equipments);
        }

        // GET api/Equipment/5
        [HttpGet("{id}")]
        public ActionResult<Equipment> Get(int id)
        {
            Equipment equipment = equipmentBL.GetById(id);
            if (equipment == null)
            {
                //מחזיר סטטוס 404 ("לא נמצא")
                return NotFound();
            }
            return Ok(equipment);
        }

        // POST api/Equipment
        [HttpPost]
        public ActionResult<Equipment> Post([FromBody] Equipment newEquipment)
        {
            Equipment created = equipmentBL.Add(newEquipment);
            if (created == null)
            {
                //מחזיר סטטוס 400 ("הבקשה שגויה")
                return BadRequest();
            }
            return Ok(created);
        }

        // PUT api/Equipment/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Equipment updatedEquipment)
        {
            bool success = equipmentBL.Update(id, updatedEquipment);
            if (!success)
            {
                return NotFound();
            }
            //מחזיר סטטוס 204 ("הפעולה הצליחה")
            return NoContent();
        }

        // DELETE api/Equipment/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool success = equipmentBL.Delete(id);
            if (!success)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}