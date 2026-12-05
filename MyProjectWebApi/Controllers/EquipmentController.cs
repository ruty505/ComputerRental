using BLL;
using DTOs;
using Microsoft.AspNetCore.Mvc;

namespace MyProjectWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentController : ControllerBase
    {
        EquipmentBL equipmentBL = new EquipmentBL();

        // GET: api/Equipment
        [HttpGet]
        public ActionResult<IEnumerable<EquipmentDTO>> Get()
        {
            IEnumerable<EquipmentDTO> equipments = equipmentBL.GetAllEquipments();
            //מחזיר סטטוס 200 ("הכל תקין")
            return Ok(equipments);
        }

        // GET api/Equipment/5
        [HttpGet("{id}")]
        public ActionResult<EquipmentDTO> Get(int id)
        {
            EquipmentDTO? equipment = equipmentBL.GetEquipmentById(id);
            if (equipment == null)
            {
                //מחזיר סטטוס 404 ("לא נמצא")
                return NotFound();
            }
            return Ok(equipment);
        }

        // POST api/Equipment
        [HttpPost]
        public IActionResult Post([FromBody] EquipmentDTO newEquipment)
        {
            bool success = equipmentBL.AddEquipment(newEquipment);
            if (!success)
            {
                //מחזיר סטטוס 400 ("הבקשה שגויה")
                return BadRequest();
            }
            return Ok();
        }

        // PUT api/Equipment/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] EquipmentDTO updatedEquipment)
        {
            bool success = equipmentBL.UpdateEquipment(id, updatedEquipment);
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
            bool success = equipmentBL.DeleteEquipment(id);
            if (!success)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}