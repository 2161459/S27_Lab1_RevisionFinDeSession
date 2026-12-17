using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;

namespace RevisionFinDeSession.Models
{
    public class Project
    {
        public int Id { get; set; }
        [DisplayName("Name")]
        public string Name { get; set; }

        // Propriété de navigation
        public List<MyTask> MyTasks { get; set; }= new List<MyTask>();

        //C'est exactement le même principe que la relation entre ZombieType et Zombie dans ZombieParty. One-to-Many (1:N).
    }
}
