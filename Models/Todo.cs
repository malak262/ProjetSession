using System.ComponentModel.DataAnnotations;
using TodoSession.Enum;
namespace TodoSession.Models
{
    public class Todo
    {
        public string libelle { get; set; }

        public string description { get; set; }
        public DateTime datelimite { get; set; }

        public State statut { get; set; }
        public Guid Id { get; set; }


        // Constructeur pour générer automatiquement l'ID
        public Todo()
        {
            Id = Guid.NewGuid();
        }
    }
}