using System.ComponentModel.DataAnnotations;

namespace TODO_tp.ViewModels
{
    public class UserVM
    {
        [Required(ErrorMessage ="Le Login est obligatoire.")]
        public String Login { get; set; }


        [Required(ErrorMessage = "Le Mot de passe est obligatoire.")]
        [DataType(DataType.Password)]
        public String Password { get; set; }
    }
}
