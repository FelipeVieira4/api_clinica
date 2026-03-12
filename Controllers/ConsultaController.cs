using Microsoft.AspNetCore.Mvc;
using ApiClinica.Models;

namespace ApiClinica.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConsultaMedicaController : ControllerBase
{
    private static List<ConsultaMedica> ConsultaMedicas = new();
    private static int _nextId = 1;

    [HttpGet]
    public IActionResult Get() => Ok(ConsultaMedicas);

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var ConsultaMedica = ConsultaMedicas.FirstOrDefault(c => c.Id == id);
        return ConsultaMedica == null ? NotFound() : Ok(ConsultaMedica);
    }

    [HttpPost]
    public IActionResult Post([FromBody] ConsultaMedica novaConsultaMedica)
    {
        // 1. Não permitir ConsultaMedica no passado
        if (novaConsultaMedica.DataHora < DateTime.Now)
        {
            return BadRequest(new { erro = "Não é possível agendar ConsultaMedicas em datas passadas." });
        }

        // 2. Não permitir choque de horário para o mesmo médico
        bool medicoOcupado = ConsultaMedicas.Any(c => c.MedicoId == novaConsultaMedica.MedicoId && c.DataHora == novaConsultaMedica.DataHora);
        if (medicoOcupado)
        {
            return BadRequest(new { erro = "Este médico já possui uma ConsultaMedica neste horário." });
        }

        // 3. Não permitir choque de horário para o mesmo paciente
        bool pacienteOcupado = ConsultaMedicas.Any(c => c.PacienteId == novaConsultaMedica.PacienteId && c.DataHora == novaConsultaMedica.DataHora);
        if (pacienteOcupado)
        {
            return BadRequest(new { erro = "Este paciente já possui uma ConsultaMedica agendada para este horário." });
        }

        novaConsultaMedica.Id = _nextId++;
        ConsultaMedicas.Add(novaConsultaMedica);
        return CreatedAtAction(nameof(GetById), new { id = novaConsultaMedica.Id }, novaConsultaMedica);
    }

    [HttpPut("{id}")]
    public IActionResult Put(int id, [FromBody] ConsultaMedica ConsultaMedicaAtualizada)
    {
        var ConsultaMedica = ConsultaMedicas.FirstOrDefault(c => c.Id == id);
        if (ConsultaMedica == null) return NotFound();

        // Aplicar as mesmas validações do POST aqui se necessário para a nova data
        ConsultaMedica.DataHora = ConsultaMedicaAtualizada.DataHora;
        ConsultaMedica.MedicoId = ConsultaMedicaAtualizada.MedicoId;
        ConsultaMedica.PacienteId = ConsultaMedicaAtualizada.PacienteId;

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var ConsultaMedica = ConsultaMedicas.FirstOrDefault(c => c.Id == id);
        if (ConsultaMedica == null) return NotFound();

        ConsultaMedicas.Remove(ConsultaMedica);
        return NoContent();
    }
}