using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Features.User
{
    public class GetUserByNameQueryValidator : AbstractValidator<GetUserByNameQuery>
    {
        public GetUserByNameQueryValidator()
        {
            RuleFor(x => x.UserName).NotEmpty().WithMessage("Поле не должно быть пустым");
        }
    }
}
