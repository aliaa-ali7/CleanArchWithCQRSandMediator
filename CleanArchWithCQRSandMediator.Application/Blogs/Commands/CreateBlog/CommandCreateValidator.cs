using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchWithCQRSandMediator.Application.Blogs.Commands.CreateBlog
{
    public class CommandCreateValidator:AbstractValidator<CommandCreate>
    {
        public CommandCreateValidator()
        {
            RuleFor(v => v.Name)
                .NotEmpty()
                .WithMessage("Name is Required.")
                .MaximumLength(200).WithMessage("Name must not exceed 200 charcter");

            RuleFor(v => v.Description)
                .NotEmpty()
                .WithMessage("Description is Required");

            RuleFor(v => v.Author)
                .NotEmpty()
                .WithMessage("Author is Required.")
                .MaximumLength(20).WithMessage("Author must not exceed 20 charcter");
        }
    }
}
