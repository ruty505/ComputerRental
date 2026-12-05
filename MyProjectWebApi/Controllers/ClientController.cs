
using BLL;
using DTOs;
using Microsoft.AspNetCore.Mvc;

namespace MyProjectWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        ClientBL clientBL = new ClientBL();
        // GET: api/Client
        [HttpGet]
        public ActionResult<IEnumerable<ClientDTO>> Get()
        {
            IEnumerable<ClientDTO> clients = clientBL.GetAllClients();
            //מחזיר סטטוס 200 ("הכל תקין")
            return Ok(clients);
        }

        // GET api/Client/5
        [HttpGet("{id}")]
        public ActionResult<ClientDTO> Get(int id)
        {
            ClientDTO? client = clientBL.GetClientById(id);
            if (client == null)
            {
                //מחזיר סטטוס 404 ("לא נמצא")
                return NotFound();
            }
            return Ok(client);
        }

        // POST api/Client
        [HttpPost]
        public IActionResult Post([FromBody] ClientDTO newClient)
        {
            bool success = clientBL.AddClient(newClient);
            if (!success)
            {
                //מחזיר סטטוס 400 ("הבקשה שגויה")
                return BadRequest();
            }
            return Ok();
        }

        // PUT api/Client/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] ClientDTO updatedClient)
        {
            bool success = clientBL.UpdateClient(id, updatedClient);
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
            bool success = clientBL.DeleteClient(id);
            if (!success)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}