using FluentValidation;
using JwtWithIdentity.Models.DTOS;
using JwtWithIdentity.Models.Entities.Concretes;

namespace JwtWithIdentity.Validations.FluentValidations;

public class TodoListItemValidator : AbstractValidator<TodoItemAddDto>
{
    public TodoListItemValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Todo title-i boş ola bilməz")
            .MaximumLength(100).WithMessage("Todo title-i 100 simvoldan uzun ola bilməz");

        RuleFor(x => x.Description)
             .NotEmpty().WithMessage("Description boş ola bilməz")
            .MaximumLength(500).WithMessage("Description 500 simvoldan uzun ola bilməz");


        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User id boş ola bilməz");


    }
}
