using System.Runtime.Serialization;

namespace CoreWebApi.Infrastructure.Soap.Types;

[DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
public class ServiceResult
{
    [DataMember(Order = 0)] public bool Success { get; set; }
    [DataMember(Order = 1)] public string? Message { get; set; }
}

[DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
public class ArticleData
{
    [DataMember(Order = 0)] public int Id { get; set; }
    [DataMember(Order = 1)] public string? Title { get; set; }
    [DataMember(Order = 2)] public string? Summary { get; set; }
    [DataMember(Order = 3)] public string? Content { get; set; }
    [DataMember(Order = 4)] public int AuthorId { get; set; }
    [DataMember(Order = 5)] public string? AuthorName { get; set; }
    [DataMember(Order = 6)] public int CategoryId { get; set; }
    [DataMember(Order = 7)] public string? CategoryName { get; set; }
    [DataMember(Order = 8)] public DateTime PublishedAt { get; set; }
    [DataMember(Order = 9)] public bool IsPublished { get; set; }
}

[CollectionDataContract(Name = "ArrayOfArticleData", Namespace = "http://WcfServiceBlogApp/Contracts", ItemName = "ArticleData")]
public class ArrayOfArticleData : List<ArticleData> { }

[DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
public class ArticleListResponse : ServiceResult
{
    [DataMember] public ArrayOfArticleData? Articles { get; set; }
}

[DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
public class ArticleResponse : ServiceResult
{
    [DataMember] public ArticleData? Article { get; set; }
}

[DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
public class CreateArticleRequest
{
    [DataMember(Order = 0)] public string? Title { get; set; }
    [DataMember(Order = 1)] public string? Summary { get; set; }
    [DataMember(Order = 2)] public string? Content { get; set; }
    [DataMember(Order = 3)] public int AuthorId { get; set; }
    [DataMember(Order = 4)] public int CategoryId { get; set; }
    [DataMember(Order = 5)] public bool IsPublished { get; set; }
}

[DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
public class UpdateArticleRequest
{
    [DataMember(Order = 0)] public int Id { get; set; }
    [DataMember(Order = 1)] public string? Title { get; set; }
    [DataMember(Order = 2)] public string? Summary { get; set; }
    [DataMember(Order = 3)] public string? Content { get; set; }
    [DataMember(Order = 4)] public int CategoryId { get; set; }
    [DataMember(Order = 5)] public bool IsPublished { get; set; }
}

[DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
public class AuthorData
{
    [DataMember(Order = 0)] public int Id { get; set; }
    [DataMember(Order = 1)] public string? FirstName { get; set; }
    [DataMember(Order = 2)] public string? LastName { get; set; }
    [DataMember(Order = 3)] public string? Email { get; set; }
    [DataMember(Order = 4)] public string? Bio { get; set; }
    [DataMember(Order = 5)] public DateTime JoinedAt { get; set; }
}

[CollectionDataContract(Name = "ArrayOfAuthorData", Namespace = "http://WcfServiceBlogApp/Contracts", ItemName = "AuthorData")]
public class ArrayOfAuthorData : List<AuthorData> { }

[DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
public class AuthorListResponse : ServiceResult
{
    [DataMember] public ArrayOfAuthorData? Authors { get; set; }
}

[DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
public class AuthorResponse : ServiceResult
{
    [DataMember] public AuthorData? Author { get; set; }
}

[DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
public class CreateAuthorRequest
{
    [DataMember(Order = 0)] public string? FirstName { get; set; }
    [DataMember(Order = 1)] public string? LastName { get; set; }
    [DataMember(Order = 2)] public string? Email { get; set; }
    [DataMember(Order = 3)] public string? Bio { get; set; }
}

[DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
public class CategoryData
{
    [DataMember(Order = 0)] public int Id { get; set; }
    [DataMember(Order = 1)] public string? Name { get; set; }
    [DataMember(Order = 2)] public string? Description { get; set; }
    [DataMember(Order = 3)] public string? Slug { get; set; }
}

[CollectionDataContract(Name = "ArrayOfCategoryData", Namespace = "http://WcfServiceBlogApp/Contracts", ItemName = "CategoryData")]
public class ArrayOfCategoryData : List<CategoryData> { }

[DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
public class CategoryListResponse : ServiceResult
{
    [DataMember] public ArrayOfCategoryData? Categories { get; set; }
}

[DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
public class CategoryResponse : ServiceResult
{
    [DataMember] public CategoryData? Category { get; set; }
}

[DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
public class CreateCategoryRequest
{
    [DataMember(Order = 0)] public string? Name { get; set; }
    [DataMember(Order = 1)] public string? Description { get; set; }
    [DataMember(Order = 2)] public string? Slug { get; set; }
}

[DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
public class CommentData
{
    [DataMember(Order = 0)] public int Id { get; set; }
    [DataMember(Order = 1)] public int ArticleId { get; set; }
    [DataMember(Order = 2)] public string? AuthorName { get; set; }
    [DataMember(Order = 3)] public string? AuthorEmail { get; set; }
    [DataMember(Order = 4)] public string? Content { get; set; }
    [DataMember(Order = 5)] public DateTime PostedAt { get; set; }
    [DataMember(Order = 6)] public bool IsApproved { get; set; }
}

[CollectionDataContract(Name = "ArrayOfCommentData", Namespace = "http://WcfServiceBlogApp/Contracts", ItemName = "CommentData")]
public class ArrayOfCommentData : List<CommentData> { }

[DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
public class CommentListResponse : ServiceResult
{
    [DataMember] public ArrayOfCommentData? Comments { get; set; }
}

[DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
public class CommentResponse : ServiceResult
{
    [DataMember] public CommentData? Comment { get; set; }
}

[DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
public class AddCommentRequest
{
    [DataMember(Order = 0)] public int ArticleId { get; set; }
    [DataMember(Order = 1)] public string? AuthorName { get; set; }
    [DataMember(Order = 2)] public string? AuthorEmail { get; set; }
    [DataMember(Order = 3)] public string? Content { get; set; }
}
