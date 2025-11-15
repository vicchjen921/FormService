using FormService.Application.Commands;
using FormService.Application.DTOs;
using FormService.Application.Interfaces;
using FormService.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace FormService.WebApi.Controllers
{
    [ApiController]
    [Route("api/forms")]
    public class FormController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IFormSubmissionRepository _repo;

        public FormController(IMediator mediator, IFormSubmissionRepository repo)
        {
            _mediator = mediator;
            _repo = repo;
        }

        [HttpPost("submit")]
        public async Task<ActionResult<FormSubmissionDto>> Submit([FromBody] JsonElement payload)
        {
            string formName = string.Empty;
            JsonElement fieldsElement = default;

            if (payload.ValueKind == JsonValueKind.Object)
            {
                if (payload.TryGetProperty("formName", out var fn))
                    formName = fn.GetString() ?? string.Empty;

                if (payload.TryGetProperty("fields", out var fe))
                    fieldsElement = fe;
                else
                    fieldsElement = payload;
            }
            else
            {
                fieldsElement = payload;
            }

            var dataJson = JsonSerializer.Serialize(fieldsElement);

            var cmd = new SubmitFormCommand
            {
                FormName = formName,
                DataJson = dataJson
            };

            var saved = await _mediator.Send(cmd);

            return CreatedAtAction(nameof(GetById), new { id = saved.Id }, saved);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var query = new GetAllSubmissionsQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            var query = new SearchSubmissionsQuery { Keyword = keyword ?? string.Empty };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return NotFound();

            var dto = new FormSubmissionDto
            {
                Id = entity.Id,
                FormName = entity.FormName,
                SubmittedAt = entity.SubmittedAt,
                DataJson = entity.DataJson
            };
            return Ok(dto);
        }
    }
}