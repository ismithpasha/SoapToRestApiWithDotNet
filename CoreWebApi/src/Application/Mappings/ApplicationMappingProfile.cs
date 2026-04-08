using AutoMapper;
using CoreWebApi.Application.DTOs.Articles;
using CoreWebApi.Application.DTOs.Authors;
using CoreWebApi.Application.DTOs.Categories;
using CoreWebApi.Application.DTOs.Comments;
using CoreWebApi.Domain.Entities;

namespace CoreWebApi.Application.Mappings;

public class ApplicationMappingProfile : Profile
{
    public ApplicationMappingProfile()
    {
        CreateMap<Article, ArticleDto>().ReverseMap();
        CreateMap<CreateArticleDto, Article>();
        CreateMap<UpdateArticleDto, Article>();

        CreateMap<Author, AuthorDto>().ReverseMap();
        CreateMap<CreateAuthorDto, Author>();

        CreateMap<Category, CategoryDto>().ReverseMap();
        CreateMap<CreateCategoryDto, Category>();

        CreateMap<Comment, CommentDto>().ReverseMap();
        CreateMap<AddCommentDto, Comment>();
    }
}
