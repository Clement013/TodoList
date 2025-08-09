using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace TodoList.Service.DTOs.Validators
{
    public class TodoStoreDTOValidator : AbstractValidator<TodoStoreDTO>
    {
        public TodoStoreDTOValidator()
        {
            RuleFor(todo => todo.Title)
                .NotEmpty()
                .WithMessage("Title is required.")
                .MaximumLength(100)
                .WithMessage("Title must not exceed 100 characters.");
            RuleFor(todo => todo.Description)
                .MaximumLength(500)
                .WithMessage("Description must not exceed 500 characters.");
            RuleFor(todo => todo.IsCompleted)
                .NotNull()
                .WithMessage("IsCompleted is required.");
        }
    }
}
