using Microsoft.AspNetCore.Mvc;
using ApiClinica.Models;

namespace ApiClinica.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PacienteController : ControllerBase
{
    private static List<Paciente> pacientes = new();
    private static int _nextId = 1;

    // GET: api/paciente
    [HttpGet]
    public IActionResult GetPacientes()
    {
        return Ok(pacientes);
    }

    // GET: api/paciente/id
    [HttpGet("{id}")]
    public IActionResult GetPacienteById(int id)
    {
        var paciente = pacientes.FirstOrDefault(p => p.Id == id);

        if (paciente == null)
            return NotFound();

        return Ok(paciente);
    }

    // POST: api/paciente
    [HttpPost]
    public IActionResult CreatePacient([FromBody] Paciente paciente)
    {
        if (paciente.DataNasc > DateOnly.FromDateTime(DateTime.Today))
        {
            return BadRequest(new { mensagem = "Data de nascimento não pode ser futura." });
        }

        paciente.Id = _nextId++;

        pacientes.Add(paciente);
        return CreatedAtAction(nameof(GetPacienteById), new { id = paciente.Id }, paciente);
    }

    // PUT: api/paciente/id
    [HttpPut("{id}")]
    public IActionResult UpdatePaciente(int id, [FromBody] Paciente pacienteAtualizado)
    {
        var pacienteExistente = pacientes.FirstOrDefault(p => p.Id == id);

        if (pacienteExistente == null)
            return NotFound(new { mensagem = "Paciente não encontrado." });

        // Validação de data (mesma lógica do POST)
        if (pacienteAtualizado.DataNasc > DateOnly.FromDateTime(DateTime.Today))
        {
            return BadRequest(new { mensagem = "Data de nascimento não pode ser futura." });
        }

        // Atualiza os campos
        pacienteExistente.Nome = pacienteAtualizado.Nome;
        pacienteExistente.Email = pacienteAtualizado.Email;
        pacienteExistente.Telefone = pacienteAtualizado.Telefone;
        pacienteExistente.DataNasc = pacienteAtualizado.DataNasc;
        pacienteExistente.Cpf = pacienteAtualizado.Cpf;

        return NoContent(); // Sucesso, mas sem conteúdo para retornar (padrão HTTP 204)
    }

    // DELETE: api/paciente/id
    [HttpDelete("{id}")]
    public IActionResult DeletePaciente(int id)
    {
        var paciente = pacientes.FirstOrDefault(p => p.Id == id);

        if (paciente == null)
            return NotFound(new { mensagem = "Paciente não encontrado." });

        pacientes.Remove(paciente);

        return NoContent(); // Sucesso na remoção (HTTP 204)
    }
}