using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TSD.Core.Entities;

/// <summary>
/// Clase del modelo de dominio que representa las facturas de una persona.
/// </summary>
[Table("facturas")]
public class Factura
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required(ErrorMessage = "La fecha es obligatoria")]
    [Column("fecha")]
    public DateTime Fecha { get; set; }

    [Required(ErrorMessage = "El monto es obligatorio")]
    [Column("monto", TypeName = "decimal(18,2)")]
    [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a 0")]
    public decimal Monto { get; set; }

    [Required(ErrorMessage = "El ID de persona es obligatorio")]
    [Column("persona_id")]
    public int PersonaId { get; set; }

    /// <summary>
    /// Referencia a la persona propietaria de la factura.
    /// </summary>
    [ForeignKey(nameof(PersonaId))]
    public virtual Persona? Persona { get; set; }
}
