using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebAppInscription.Models
{
    public class AnneeScolaire
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le code est requis")]
        [Display(Name = "Code")]
        [StringLength(20)]
        public required string Code { get; set; }

        [Required(ErrorMessage = "Le libellé est requis")]
        [Display(Name = "Libellé")]
        [StringLength(100)]
        public required string Libelle { get; set; }

        [Display(Name = "Statut")]
        public Statut Statut { get; set; }

        public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
    }
}