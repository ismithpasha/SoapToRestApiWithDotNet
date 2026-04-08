using AutoMapper;
using CoreWebApi.Domain.Entities;
using CoreWebApi.Infrastructure.Soap.Types;

namespace CoreWebApi.Infrastructure.Mappings;

public class SoapMappingProfile : Profile
{
    public SoapMappingProfile()
    {
        CreateMap<ArticleData, Article>()
            .ForMember(d => d.Title,        o => o.MapFrom(s => s.Title ?? string.Empty))
            .ForMember(d => d.Summary,      o => o.MapFrom(s => s.Summary ?? string.Empty))
            .ForMember(d => d.Content,      o => o.MapFrom(s => s.Content ?? string.Empty))
            .ForMember(d => d.AuthorName,   o => o.MapFrom(s => s.AuthorName ?? string.Empty))
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.CategoryName ?? string.Empty));

        CreateMap<Article, CreateArticleRequest>()
            .ForMember(d => d.Title,       o => o.MapFrom(s => s.Title))
            .ForMember(d => d.Summary,     o => o.MapFrom(s => s.Summary))
            .ForMember(d => d.Content,     o => o.MapFrom(s => s.Content))
            .ForMember(d => d.AuthorId,    o => o.MapFrom(s => s.AuthorId))
            .ForMember(d => d.CategoryId,  o => o.MapFrom(s => s.CategoryId))
            .ForMember(d => d.IsPublished, o => o.MapFrom(s => s.IsPublished));

        CreateMap<Article, UpdateArticleRequest>()
            .ForMember(d => d.Id,          o => o.MapFrom(s => s.Id))
            .ForMember(d => d.Title,       o => o.MapFrom(s => s.Title))
            .ForMember(d => d.Summary,     o => o.MapFrom(s => s.Summary))
            .ForMember(d => d.Content,     o => o.MapFrom(s => s.Content))
            .ForMember(d => d.CategoryId,  o => o.MapFrom(s => s.CategoryId))
            .ForMember(d => d.IsPublished, o => o.MapFrom(s => s.IsPublished));

        CreateMap<AuthorData, Author>()
            .ForMember(d => d.FirstName, o => o.MapFrom(s => s.FirstName ?? string.Empty))
            .ForMember(d => d.LastName,  o => o.MapFrom(s => s.LastName ?? string.Empty))
            .ForMember(d => d.Email,     o => o.MapFrom(s => s.Email ?? string.Empty))
            .ForMember(d => d.Bio,       o => o.MapFrom(s => s.Bio ?? string.Empty));

        CreateMap<Author, CreateAuthorRequest>()
            .ForMember(d => d.FirstName, o => o.MapFrom(s => s.FirstName))
            .ForMember(d => d.LastName,  o => o.MapFrom(s => s.LastName))
            .ForMember(d => d.Email,     o => o.MapFrom(s => s.Email))
            .ForMember(d => d.Bio,       o => o.MapFrom(s => s.Bio));

        CreateMap<CategoryData, Category>()
            .ForMember(d => d.Name,        o => o.MapFrom(s => s.Name ?? string.Empty))
            .ForMember(d => d.Description, o => o.MapFrom(s => s.Description ?? string.Empty))
            .ForMember(d => d.Slug,        o => o.MapFrom(s => s.Slug ?? string.Empty));

        CreateMap<Category, CreateCategoryRequest>()
            .ForMember(d => d.Name,        o => o.MapFrom(s => s.Name))
            .ForMember(d => d.Description, o => o.MapFrom(s => s.Description))
            .ForMember(d => d.Slug,        o => o.MapFrom(s => s.Slug));

        CreateMap<CommentData, Comment>()
            .ForMember(d => d.AuthorName,  o => o.MapFrom(s => s.AuthorName ?? string.Empty))
            .ForMember(d => d.AuthorEmail, o => o.MapFrom(s => s.AuthorEmail ?? string.Empty))
            .ForMember(d => d.Content,     o => o.MapFrom(s => s.Content ?? string.Empty));

        CreateMap<Comment, AddCommentRequest>()
            .ForMember(d => d.ArticleId,   o => o.MapFrom(s => s.ArticleId))
            .ForMember(d => d.AuthorName,  o => o.MapFrom(s => s.AuthorName))
            .ForMember(d => d.AuthorEmail, o => o.MapFrom(s => s.AuthorEmail))
            .ForMember(d => d.Content,     o => o.MapFrom(s => s.Content));
    }
}
