using Microsoft.AspNetCore.Mvc;
using PortifolioCaio.api.Models;
using PortifolioCaio.api.Services;

namespace PortifolioCaio.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactController : Controller
    {
        private readonly ContactService _service;
        public ContactController(ContactService service)
        {
            _service = service;
        }

        [HttpPost("send")]
        public IActionResult SendContact([FromBody] Contact contact)
        {
            if (string.IsNullOrWhiteSpace(contact.Name) || string.IsNullOrWhiteSpace(contact.Email) || string.IsNullOrWhiteSpace(contact.Message))
            {
                return BadRequest(new { message = "Preencha todos os campos." });
            }

            var sent = _service.SendContact(contact);

            if (!sent)
                return StatusCode(500, new { message = "Erro ao enviar o e-mail. Tente novamente." });

            return Ok(new { message = "Mensagem enviada com sucesso!" });
        }
    }
}
