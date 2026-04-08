using AutoMapper;
using CoreWebApi.Application.DTOs.Comments;
using CoreWebApi.Application.Interfaces;
using CoreWebApi.Domain.Entities;
using CoreWebApi.Domain.Exceptions;
using CoreWebApi.Domain.Interfaces;

namespace CoreWebApi.Application.Services;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _repository;
    private readonly IMapper _mapper;

    public CommentService(ICommentRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CommentDto>> GetByArticleAsync(int articleId)
    {
        var comments = await _repository.GetByArticleAsync(articleId);
        return _mapper.Map<IEnumerable<CommentDto>>(comments);
    }

    public async Task<CommentDto> AddAsync(AddCommentDto dto)
    {
        var comment = _mapper.Map<Comment>(dto);
        var created = await _repository.AddAsync(comment);
        return _mapper.Map<CommentDto>(created);
    }

    public async Task ApproveAsync(int id)
    {
        var approved = await _repository.ApproveAsync(id);
        if (!approved)
            throw new NotFoundException(nameof(Comment), id);
    }

    public async Task DeleteAsync(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted)
            throw new NotFoundException(nameof(Comment), id);
    }
}
