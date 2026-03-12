using System.ComponentModel.DataAnnotations;

namespace ApiClinica.Models;

public class ConsultaMedica
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O ID do paciente é obrigatório.")]
    public int PacienteId { get; set; }

    [Required(ErrorMessage = "O ID do médico é obrigatório.")]
    public int MedicoId { get; set; }

    [Required(ErrorMessage = "A data e hora da consulta devem ser informadas.")]
    public DateTime DataHora { get; set; }
}