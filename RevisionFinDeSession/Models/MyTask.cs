using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace RevisionFinDeSession.Models
{
    public class MyTask
    {
        public int Id { get; set; }

        //Le nom d’une tâche doit avoir une longueur entre 4 et 64.
        [Required]
        [StringLength(64, MinimumLength = 4)]
        public string Name { get; set; }

        //Les commentaires (Comments) doivent faire entre 10 et 1024 caractères
        [Required]
        [StringLength(1024, MinimumLength = 10)]
        public string Comments { get; set; }

        public DateTime? CompletionDate { get; set; }

        // Clé étrangère
        public int ProjectId { get; set; }

        // Propriété de navigation
        public Project? Project { get; set; }
    }
}
