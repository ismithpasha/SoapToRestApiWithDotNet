using AutoMapper;
using CoreWebApi.Domain.Entities;
using CoreWebApi.Domain.Exceptions;
using CoreWebApi.Domain.Interfaces;
using CoreWebApi.Infrastructure.Soap.Contracts;
using CoreWebApi.Infrastructure.Soap.Types;
using Polly;

namespace CoreWebApi.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly IBlogServiceContract _soapClient;
    private readonly IAsyncPolicy _policy;
    private readonly IMapper _mapper;

    public CategoryRepository(IBlogServiceContract soapClient, IAsyncPolicy policy, IMapper mapper)
    {
        _soapClient = soapClient;
        _policy = policy;
        _mapper = mapper;
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        var response = await _policy.ExecuteAsync(() => _soapClient.GetAllCategoriesAsync());
        EnsureSuccess(response);
        return _mapper.Map<IEnumerable<Category>>(response.Categories ?? []);
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        var response = await _policy.ExecuteAsync(() => _soapClient.GetCategoryByIdAsync(id));
        if (!response.Success || response.Category is null)
            return null;
        return _mapper.Map<Category>(response.Category);
    }

    public async Task<Category> CreateAsync(Category category)
    {
        var request = _mapper.Map<CreateCategoryRequest>(category);
        var response = await _policy.ExecuteAsync(() => _soapClient.CreateCategoryAsync(request));
        EnsureSuccess(response);
        return _mapper.Map<Category>(response.Category!);
    }

    private static void EnsureSuccess(ServiceResult result)
    {
        if (!result.Success)
            throw new SoapFaultException(result.Message ?? "SOAP service returned a failure.");
    }
}
