using TODO_tp.Models;
using TODO_tp.ViewModels;

namespace TODO_tp.Mappers
{
    public class TodoMapper
    {
        public static Todo GetTodoFromTodoAddVM(TodoAddVM vm)
        {
            Todo todo = new Todo();
            todo.Libelle = vm.Libelle;
            todo.Description = vm.Description;
            todo.State = vm.State;
            todo.DateLimite = vm.DateLimite;

            return todo;
        }


    }
}
