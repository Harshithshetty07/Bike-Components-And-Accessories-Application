using ComponentService.Data;
using ComponentService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComponentService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ComponentsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ComponentsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<Component>>> GetAll()
    {
        return await _db.Components.OrderBy(c => c.Id).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Component>> GetById(int id)
    {
        var component = await _db.Components.FindAsync(id);
        if (component == null) return NotFound();
        return component;
    }

    [HttpPost]
    public async Task<ActionResult<Component>> Create(Component component)
    {
        component.Id = 0;
        component.CreatedAt = DateTime.UtcNow;
        _db.Components.Add(component);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = component.Id }, component);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Component updated)
    {
        var component = await _db.Components.FindAsync(id);
        if (component == null) return NotFound();

        component.Name = updated.Name;
        component.Category = updated.Category;
        component.Brand = updated.Brand;
        component.Description = updated.Description;
        component.Price = updated.Price;

        await _db.SaveChangesAsync();
        return NoContent();

    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var component = await _db.Components.FindAsync(id);
        if (component == null) return NotFound();

        _db.Components.Remove(component);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}