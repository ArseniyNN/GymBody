using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Features.Users
{
    public class UpdateProfileCommandValidator : AbstractValidator<UpdateProfileCommand>
    {
        public UpdateProfileCommandValidator()
        {
            RuleFor(x => x.UserName).NotEmpty().WithMessage("Имя не должно быть пустым")
            .MaximumLength(30).WithMessage("Максимальная длинна имени 30 символов");

            RuleFor(x => x.Bio).MaximumLength(500).WithMessage("Максимальная длинна биографии 500 символов");
        }
    }
}
