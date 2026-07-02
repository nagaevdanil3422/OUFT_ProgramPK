using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OUFT.PriemComission.DTOs;
using OUFT.PriemComission.Services;

using OUFT.PriemComission.Models;

namespace OUFT.PriemComission.Controllers
{
    //[Authorize(Roles = "Admin,Employee")]
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentsController : ControllerBase
    {
        private readonly IDocumentService _documentService;

        public DocumentsController(IDocumentService documentService)
        {
            _documentService = documentService;
        }

        [HttpGet("application/{applicationId}")]
        public async Task<IActionResult> GetByApplication(int applicationId)
        {
            var documents = await _documentService.GetDocumentsByApplicationAsync(applicationId);
            return Ok(documents);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DocumentCreateDto dto, [FromQuery] int applicationId)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var document = await _documentService.AddDocumentAsync(applicationId, dto);
                return CreatedAtAction(nameof(GetByApplication), new { applicationId = applicationId }, document);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _documentService.DeleteDocumentAsync(id);
            if (!result)
                return NotFound($"Документ с ID {id} не найден");
            return NoContent();
        }
    }
}