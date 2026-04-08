using AutoMapper;
using CoreWebApi.Domain.Entities;
using CoreWebApi.Domain.Exceptions;
using CoreWebApi.Domain.Interfaces;
using CoreWebApi.Infrastructure.Soap.Contracts;
using CoreWebApi.Infrastructure.Soap.Types;
using Polly;

namespace CoreWebApi.Infrastructure.Repositories;

public class ArticleRepository : IArticleRepository
{
    private readonly IBlogServiceContract _soapClient;
    private readonly IAsyncPolicy _policy;
    private readonly IMapper _mapper;

    public ArticleRepository(IBlogServiceContract soapClient, IAsyncPolicy policy, IMapper mapper)
    {
        _soapClient = soapClient;
        _policy = policy;
        _mapper = mapper;
    }

    public async Task<IEnumerable<Article>> GetAllAsync()
    {
        var response = await _policy.ExecuteAsync(() => _soapClient.GetAllArticlesAsync());
        EnsureSuccess(response);
        return _mapper.Map<IEnumerable<Article>>(response.Articles ?? []);
    }

    public async Task<Article?> GetByIdAsync(int id)
    {
        var response = await _policy.ExecuteAsync(() => _soapClient.GetArticleByIdAsync(id));
        if (!response.Success || response.Article is null)
            return null;
        return _mapper.Map<Article>(response.Article);
    }

    public async Task<IEnumerable<Article>> GetByCategoryAsync(int categoryId)
    {
        var response = await _policy.ExecuteAsync(() => _soapClient.GetArticlesByCategoryAsync(categoryId));
        EnsureSuccess(response);
        return _mapper.Map<IEnumerable<Article>>(response.Articles ?? []);
    }

    public async Task<IEnumerable<Article>> GetByAuthorAsync(int authorId)
    {
        var response = await _policy.ExecuteAsync(() => _soapClient.GetArticlesByAuthorAsync(authorId));
        EnsureSuccess(response);
        return _mapper.Map<IEnumerable<Article>>(response.Articles ?? []);
    }

    public async Task<Article> CreateAsync(Article article)
    {
        var request = _mapper.Map<CreateArticleRequest>(article);
        var response = await _policy.ExecuteAsync(() => _soapClient.CreateArticleAsync(request));
        EnsureSuccess(response);
        return _mapper.Map<Article>(response.Article!);
    }

    public async Task<Article> UpdateAsync(Article article)
    {
        var request = _mapper.Map<UpdateArticleRequest>(article);
        var response = await _policy.ExecuteAsync(() => _soapClient.UpdateArticleAsync(request));
        EnsureSuccess(response);
        return _mapper.Map<Article>(response.Article!);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _policy.ExecuteAsync(() => _soapClient.DeleteArticleAsync(id));
        return response.Success;
    }

    private static void EnsureSuccess(ServiceResult result)
    {
        if (!result.Success)
            throw new SoapFaultException(result.Message ?? "SOAP service returned a failure.");
    }
}
