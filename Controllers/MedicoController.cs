using Microsoft.AspNetCore.Mvc;
using ApiClinica.Models;

namespace ApiClinica.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MedicoController : ControllerBase
{
    private static List<Medico> medicos = new();
    private static int _nextId = 1;

    [HttpGet]
    public IActionResult Get() => Ok(medicos);

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var medico = medicos.FirstOrDefault(m => m.Id == id);
        return medico == null ? NotFound() : Ok(medico);
    }

    [HttpPost]
    public IActionResult Post([FromBody] Medico medico)
    {
        medico.Id = _nextId++;
        medicos.Add(medico);
        return CreatedAtAction(nameof(GetById), new { id = medico.Id }, medico);
    }

    [HttpPut("{id}")]
    public IActionResult Put(int id, [FromBody] Medico medicoAtualizado)
    {
        var medico = medicos.FirstOrDefault(m => m.Id == id);
        if (medico == null) return NotFound();

        medico.Nome = medicoAtualizado.Nome;
        medico.Email = medicoAtualizado.Email;
        medico.Telefone = medicoAtualizado.Telefone;
        medico.Crm = medicoAtualizado.Crm;

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var medico = medicos.FirstOrDefault(m => m.Id == id);
        if (medico == null) return NotFound();

        medicos.Remove(medico);
        return NoContent();
    }
}