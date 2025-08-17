using Domain.Requests;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ClientesController : ControllerBase
    {
        [HttpGet("{id}/extrato")]
        public IActionResult Get([FromRoute] int id)
        {
            return Ok(id);
        }

        [HttpPost("{id}/transacoes")]
        public IActionResult Post([FromRoute] int id, [FromBody] AddTransactionRequest req)
        {
            return Ok(id);
        }
    }
}
