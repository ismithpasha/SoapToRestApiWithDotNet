using AutoMapper;
using CoreWebApi.Domain.Entities;
using CoreWebApi.Domain.Exceptions;
using CoreWebApi.Domain.Interfaces;
using CoreWebApi.Infrastructure.Soap.Contracts;
using CoreWebApi.Infrastructure.Soap.Types;
using Polly;

namespace CoreWebApi.Infrastructure.Repositories;

public class AuthorRepository : IAuthorRepository
{
    private readonly IBlogServiceContract _soapClient;
    private readonly IAsyncPolicy _policy;
    private readonly IMapper _mapper;

    public AuthorRepository(IBlogServiceContract soapClient, IAsyncPolicy policy, IMapper mapper)
    {
        _soapClient = soapClient;
        _policy = policy;
        _mapper = mapper;
    }

    public async Task<IEnumerable<Author>> GetAllAsync()
    {
        var response = await _policy.ExecuteAsync(() => _soapClient.GetAllAuthorsAsync());
        EnsureSuccess(response);
        return _mapper.Map<IEnumerable<Author>>(response.Authors ?? []);
    }

    public async Task<Author?> GetByIdAsync(int id)
    {
        var response = await _policy.ExecuteAsync(() => _soapClient.GetAuthorByIdAsync(id));
        if (!response.Success || response.Author is null)
            return null;
        return _mapper.Map<Author>(response.Author);
    }

    public async Task<Author> CreateAsync(Author author)
    {
        var request = _mapper.Map<CreateAuthorRequest>(author);
        var response = await _policy.ExecuteAsync(() => _soapClient.CreateAuthorAsync(request));
        EnsureSuccess(response);
        return _mapper.Map<Author>(response.Author!);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _policy.ExecuteAsync(() => _soapClient.DeleteAuthorAsync(id));
        return response.Success;
    }

    private static void EnsureSuccess(ServiceResult result)
    {
        if (!result.Success)
            throw new SoapFaultException(result.Message ?? "SOAP service returned a failure.");
    }
}
