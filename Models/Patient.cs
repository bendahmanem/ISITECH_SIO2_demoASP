using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace demoASP.Models;

public class Patient
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string Nom { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string Prenom { get; set; } = string.Empty;

    [Column(TypeName = "date")]
    public DateTime DateNaissance { get; set; }

    [StringLength(100)]
    [Column(TypeName = "varchar(100)")]
    public string? Email { get; set; }

    [StringLength(20)]
    [Column(TypeName = "varchar(20)")]
    public string? Telephone { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateCreation { get; set; } = DateTime.Now;

    // Propriétés calculées (non mappées)
    [NotMapped]
    public int Age => DateTime.Now.Year - DateNaissance.Year;

    [NotMapped]
    public string NomComplet => $"{Prenom} {Nom}";
}