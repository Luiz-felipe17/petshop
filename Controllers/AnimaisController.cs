using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _19._08.Data;
using _19._08.Models;

namespace _19._08.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnimaisController(PetShopDbContext context) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Animal>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Animal>>> Listar()
        => Ok(await context.Animais.AsNoTracking().OrderBy(a => a.Nome).ToListAsync());

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Animal), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Animal>> ObterPorId(int id)
    {
        var animal = await context.Animais.FindAsync(id);
        return animal is null ? NotFound() : Ok(animal);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Animal), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Animal>> Criar(Animal animal)
    {
        context.Animais.Add(animal);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(ObterPorId), new { id = animal.Id }, animal);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Atualizar(int id, Animal animal)
    {
        if (id != animal.Id) return BadRequest("O id da rota deve ser igual ao id do animal.");
        if (!await context.Animais.AnyAsync(a => a.Id == id)) return NotFound();

        context.Entry(animal).State = EntityState.Modified;
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(int id)
    {
        var animal = await context.Animais.FindAsync(id);
        if (animal is null) return NotFound();

        context.Animais.Remove(animal);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
