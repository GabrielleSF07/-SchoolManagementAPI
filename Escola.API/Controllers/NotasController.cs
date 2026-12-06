using Escola.Aplicattion.Interfaces;
using Escola.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Escola.API.Controllers;

[ApiController]
[Route("api/notas")]
public class NotasController : ControllerBase
{
    private readonly INotaService _service;

    public NotasController(INotaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<NotaGetDTO>>> GetAll()
    {
        var itens = await _service.GetAllAsync();
        return Ok(itens);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<NotaGetDTO>> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<NotaGetDTO>> Create([FromBody] NotaPostDTO dto)
    {
        var item = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<NotaGetDTO>> Update(int id, [FromBody] NotaPutDTO dto)
    {
        if (id != dto.Id)
        {
            ModelState.AddModelError(nameof(dto.Id), "O ID do corpo deve ser igual ao ID da rota.");
            return ValidationProblem(ModelState);
        }

        var item = await _service.UpdateAsync(dto);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _service.DeleteAsync(id);
        return item is null ? NotFound() : NoContent();
    }
}
