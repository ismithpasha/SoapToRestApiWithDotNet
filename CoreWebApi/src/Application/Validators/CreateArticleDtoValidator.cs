using FluentValidation;
using CoreWebApi.Application.DTOs.Articles;

namespace CoreWebApi.Application.Validators;

public class CreateArticleDtoValidator : AbstractValidator<CreateArticleDto>
{
    public CreateArticleDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Summary).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Content).NotEmpty();
        RuleFor(x => x.AuthorId).GreaterThan(0);
        RuleFor(x => x.CategoryId).GreaterThan(0);
    }
}
