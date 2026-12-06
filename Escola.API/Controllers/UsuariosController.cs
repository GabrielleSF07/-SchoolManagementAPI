using Escola.Aplicattion.Interfaces;
using Escola.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Escola.API.Controllers;

[ApiController]
[Route("api/usuarios")]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _service;

    public UsuariosController(IUsuarioService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<UsuarioGetDTO>>> GetAll()
    {
        var itens = await _service.GetAllAsync();
        return Ok(itens);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UsuarioGetDTO>> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<UsuarioGetDTO>> Create([FromBody] UsuarioPostDTO dto)
    {
        var item = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<UsuarioGetDTO>> Update(int id, [FromBody] UsuarioPutDTO dto)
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
