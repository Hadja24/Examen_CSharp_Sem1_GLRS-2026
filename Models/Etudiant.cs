using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebAppInscription.Models
{
    public class Etudiant
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le matricule est requis")]
        [Display(Name = "Matricule")]
        [StringLength(20)]
        public required string Matricule { get; set; }

        [Required(ErrorMessage = "Le nom est requis")]
        [Display(Name = "Nom")]
        [StringLength(50)]
        public required string Nom { get; set; }

        [Required(ErrorMessage = "Le prénom est requis")]
        [Display(Name = "Prénom")]
        [StringLength(50)]
        public required string Prenom { get; set; }

        public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();

        [Display(Name = "Nom Complet")]
        public string NomComplet => $"{Prenom} {Nom}";
    }
}