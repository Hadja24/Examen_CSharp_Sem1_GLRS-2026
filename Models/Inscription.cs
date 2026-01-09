using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppInscription.Models
{
    public class Inscription
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "La date est requise")]
        [Display(Name = "Date d'inscription")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Date { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Le montant est requis")]
        [Display(Name = "Montant")]
        [Range(0, double.MaxValue, ErrorMessage = "Le montant doit être positif")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Montant { get; set; }

        // Foreign keys
        [Display(Name = "Étudiant")]
        public int EtudiantId { get; set; }

        [Display(Name = "Année Scolaire")]
        public int AnneeScolaireId { get; set; }

        [Display(Name = "Classe")]
        public int ClasseId { get; set; }

        // Navigation properties
        [ForeignKey("EtudiantId")]
        public virtual Etudiant? Etudiant { get; set; }

        [ForeignKey("AnneeScolaireId")]
        public virtual AnneeScolaire? AnneeScolaire { get; set; }

        [ForeignKey("ClasseId")]
        public virtual Classe? Classe { get; set; }
    }
}