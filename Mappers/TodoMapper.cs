using TodoSession.Models;
using TodoSession.ViewModels;


namespace TodoSession.Mappers
{
    public class TodoMapper
    {
        public static Todo GetTodoFromTodoAddVM(TodoAddVM vm)
        {
            return new Todo
            {
                libelle = vm.libelle,
                description = vm.description,
                datelimite = vm.datelimite,
                statut = vm.statut
            };
        }

        public static TodoEditVM GetTodoEditVMFromTodo(Todo todo)
        {
            return new TodoEditVM
            {
                Id = todo.Id,
                libelle = todo.libelle,
                description = todo.description,
                datelimite = todo.datelimite,
                statut = todo.statut
            };
        }

        public static void UpdateTodoFromEditVM(Todo todo, TodoEditVM vm)
        {
            todo.libelle = vm.libelle;
            todo.description = vm.description;
            todo.datelimite = vm.datelimite;
            todo.statut = vm.statut;
        }
    }
}