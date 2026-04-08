using FluentValidation;
using CoreWebApi.Application.DTOs.Comments;

namespace CoreWebApi.Application.Validators;

public class AddCommentDtoValidator : AbstractValidator<AddCommentDto>
{
    public AddCommentDtoValidator()
    {
        RuleFor(x => x.ArticleId).GreaterThan(0);
        RuleFor(x => x.AuthorName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.AuthorEmail).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.Content).NotEmpty().MaximumLength(2000);
    }
}
