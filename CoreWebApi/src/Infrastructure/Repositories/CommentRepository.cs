using AutoMapper;
using CoreWebApi.Domain.Entities;
using CoreWebApi.Domain.Exceptions;
using CoreWebApi.Domain.Interfaces;
using CoreWebApi.Infrastructure.Soap.Contracts;
using CoreWebApi.Infrastructure.Soap.Types;
using Polly;

namespace CoreWebApi.Infrastructure.Repositories;

public class CommentRepository : ICommentRepository
{
    private readonly IBlogServiceContract _soapClient;
    private readonly IAsyncPolicy _policy;
    private readonly IMapper _mapper;

    public CommentRepository(IBlogServiceContract soapClient, IAsyncPolicy policy, IMapper mapper)
    {
        _soapClient = soapClient;
        _policy = policy;
        _mapper = mapper;
    }

    public async Task<IEnumerable<Comment>> GetByArticleAsync(int articleId)
    {
        var response = await _policy.ExecuteAsync(() => _soapClient.GetCommentsByArticleAsync(articleId));
        EnsureSuccess(response);
        return _mapper.Map<IEnumerable<Comment>>(response.Comments ?? []);
    }

    public async Task<Comment> AddAsync(Comment comment)
    {
        var request = _mapper.Map<AddCommentRequest>(comment);
        var response = await _policy.ExecuteAsync(() => _soapClient.AddCommentAsync(request));
        EnsureSuccess(response);
        return _mapper.Map<Comment>(response.Comment!);
    }

    public async Task<bool> ApproveAsync(int id)
    {
        var response = await _policy.ExecuteAsync(() => _soapClient.ApproveCommentAsync(id));
        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _policy.ExecuteAsync(() => _soapClient.DeleteCommentAsync(id));
        return response.Success;
    }

    private static void EnsureSuccess(ServiceResult result)
    {
        if (!result.Success)
            throw new SoapFaultException(result.Message ?? "SOAP service returned a failure.");
    }
}
