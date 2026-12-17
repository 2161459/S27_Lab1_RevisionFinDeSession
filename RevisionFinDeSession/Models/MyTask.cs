using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace RevisionFinDeSession.Models
{
    public class MyTask
    {
        public int Id { get; set; }

        //Le nom d’une tâche doit avoir une longueur entre 4 et 64.
        //Modifier Pour la traduction MyTask
        [Display(Name = "Name")]
        [Required(ErrorMessage = "Required")]
        [StringLength(64, MinimumLength = 4, ErrorMessage = "StringLength")]
        public string Name { get; set; }


        //Les commentaires (Comments) doivent faire entre 10 et 1024 caractères
        //Modifier pour la traduction MyTask
        [Display(Name = "Comments")]
        [Required(ErrorMessage = "Required")]
        [StringLength(1024, MinimumLength = 10, ErrorMessage = "StringLength")]
        public string Comments { get; set; }

        public DateTime? CompletionDate { get; set; }

        // Clé étrangère
        //Pour la traduction MyTask
        [Display(Name = "Project")]
        public int ProjectId { get; set; }

        // Propriété de navigation
        public Project? Project { get; set; }
    }
}
