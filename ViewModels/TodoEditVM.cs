using System.ComponentModel.DataAnnotations;
using TODO_tp.Enums;

namespace TODO_tp.ViewModels
{
    public class TodoEditVM
    {
        [Required(ErrorMessage = "Le libelle est obligatoire")]
        public string Libelle { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateLimite { get; set; }
    }
}
