using TODO_tp.Enums;
using TODO_tp.ViewModels;
using TODO_tp.Mappers;

namespace TODO_tp.Models

{
    public class Todo
    {
        public string Libelle { get; set; }
        public string Description { get; set; }
        public State State { get; set; }
        public DateTime DateLimite { get; set; }

    }
    }
 