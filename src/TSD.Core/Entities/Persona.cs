using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TSD.Core.Entities;

/// <summary>
/// Clase del modelo de dominio que representa a una persona.
/// Todos los atributos son obligatorios excepto ApellidoMaterno.
/// </summary>
[Table("personas")]
public class Persona
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres")]
    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El apellido paterno es obligatorio")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El apellido paterno debe tener entre 2 y 100 caracteres")]
    [Column("apellido_paterno")]
    public string ApellidoPaterno { get; set; } = string.Empty;

    [StringLength(100)]
    [Column("apellido_materno")]
    public string? ApellidoMaterno { get; set; }

    [Required(ErrorMessage = "La identificación es obligatoria")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "La identificación debe tener entre 1 y 50 caracteres")]
    [Column("identificacion")]
    public string Identificacion { get; set; } = string.Empty;

    /// <summary>
    /// Colección de facturas asociadas a esta persona.
    /// Relación uno a muchos.
    /// </summary>
    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();

    /// <summary>
    /// Obtiene el nombre completo de la persona.
    /// </summary>
    [NotMapped]
    public string NombreCompleto => string.IsNullOrWhiteSpace(ApellidoMaterno)
        ? $"{Nombre} {ApellidoPaterno}"
        : $"{Nombre} {ApellidoPaterno} {ApellidoMaterno}";
}
