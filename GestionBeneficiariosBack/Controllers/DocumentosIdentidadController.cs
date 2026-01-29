using GestionBeneficiariosBack.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestionBeneficiariosBack.Controllers
{
    [ApiController]
    [Route("api/documentos-identidad")]
    public class DocumentosIdentidadController : ControllerBase
    {
        private readonly IDocumentoIdentidadService _service;

        public DocumentosIdentidadController(IDocumentoIdentidadService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var documentos = await _service.GetAllAsync();
            return Ok(documentos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var documento = await _service.GetByIdAsync(id);
            if (documento == null)
                return NotFound();

            return Ok(documento);
        }
        [HttpPost]
        public async Task<IActionResult> Post(DocumentoIdentidad documento)
        {
            var creado = await _service.CreateAsync(documento);
            return CreatedAtAction(nameof(Get), new { id = creado.Id }, creado);
        }
    }
}
