using BL;
using Entities;
using Microsoft.AspNetCore.Mvc;

namespace MyProjectWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private readonly ClientBL clientBL = new ClientBL();

        // GET: api/Client
        [HttpGet]
        public ActionResult<IEnumerable<Client>> Get()
        {
            List<Client> clients = clientBL.GetAll();
            if (clients == null)
            {
                //מחזיר סטטוס 500 ("שגיאת שרת")
                return StatusCode(500);
            }
            //מחזיר סטטוס 200 ("הכל תקין")
            return Ok(clients);
        }

        // GET api/Client/5
        [HttpGet("{id}")]
        public ActionResult<Client> Get(int id)
        {
            Client client = clientBL.GetById(id);
            if (client == null)
            {
                //מחזיר סטטוס 404 ("לא נמצא")
                return NotFound();
            }
            return Ok(client);
        }

        // POST api/Client
        [HttpPost]
        public ActionResult<Client> Post([FromBody] Client newClient)
        {
            Client created = clientBL.Add(newClient);
            if (created == null)
            {
                //מחזיר סטטוס 400 ("הבקשה שגויה")
                return BadRequest();
            }
            return Ok(created);
        }

        // PUT api/Client/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Client updatedClient)
        {
            bool success = clientBL.Update(id, updatedClient);
            if (!success)
            {
                return NotFound();
            }
            //מחזיר סטטוס 204 ("הפעולה הצליחה")
            return NoContent();
        }

        // DELETE api/Client/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool success = clientBL.Delete(id);
            if (!success)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}