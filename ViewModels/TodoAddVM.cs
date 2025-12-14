using System.ComponentModel.DataAnnotations;
using TODO_tp.Enums;

namespace TODO_tp.ViewModels
{
    public class TodoAddVM
    {
        [Required]
        public string Libelle { get; set; }
       
        [Required]
        public string Description { get; set; }
       
        [Required]
        public State State { get; set; }
       
        [Required]
        [DataType(DataType.Date)]
        public DateTime DateLimite { get; set; }

    }
}
