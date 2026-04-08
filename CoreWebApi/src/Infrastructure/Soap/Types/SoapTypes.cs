using System.Runtime.Serialization;

namespace CoreWebApi.Infrastructure.Soap.Types;

[DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
public class ServiceResult
{
    [DataMember] public bool Success { get; set; }
    [DataMember] public string? Message { get; set; }
}

[DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
public class ArticleData
{
    [DataMember] public int Id { get; set; }
    [DataMember] public string? Title { get; set; }
    [DataMember] public string? Summary { get; set; }
    [DataMember] public string? Content { get; set; }
    [DataMember] public int AuthorId { get; set; }
    [DataMember] public string? AuthorName { get; set; }
    [DataMember] public int CategoryId { get; set; }
    [DataMember] public string? CategoryName { get; set; }
    [DataMember] public DateTime PublishedAt { get; set; }
    [DataMember] public bool IsPublished { get; set; }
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
    [DataMember] public string? Title { get; set; }
    [DataMember] public string? Summary { get; set; }
    [DataMember] public string? Content { get; set; }
    [DataMember] public int AuthorId { get; set; }
    [DataMember] public int CategoryId { get; set; }
    [DataMember] public bool IsPublished { get; set; }
}

[DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
public class UpdateArticleRequest
{
    [DataMember] public int Id { get; set; }
    [DataMember] public string? Title { get; set; }
    [DataMember] public string? Summary { get; set; }
    [DataMember] public string? Content { get; set; }
    [DataMember] public int CategoryId { get; set; }
    [DataMember] public bool IsPublished { get; set; }
}

[DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
public class AuthorData
{
    [DataMember] public int Id { get; set; }
    [DataMember] public string? FirstName { get; set; }
    [DataMember] public string? LastName { get; set; }
    [DataMember] public string? Email { get; set; }
    [DataMember] public string? Bio { get; set; }
    [DataMember] public DateTime JoinedAt { get; set; }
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
    [DataMember] public string? FirstName { get; set; }
    [DataMember] public string? LastName { get; set; }
    [DataMember] public string? Email { get; set; }
    [DataMember] public string? Bio { get; set; }
}

[DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
public class CategoryData
{
    [DataMember] public int Id { get; set; }
    [DataMember] public string? Name { get; set; }
    [DataMember] public string? Description { get; set; }
    [DataMember] public string? Slug { get; set; }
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
    [DataMember] public string? Name { get; set; }
    [DataMember] public string? Description { get; set; }
    [DataMember] public string? Slug { get; set; }
}

[DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
public class CommentData
{
    [DataMember] public int Id { get; set; }
    [DataMember] public int ArticleId { get; set; }
    [DataMember] public string? AuthorName { get; set; }
    [DataMember] public string? AuthorEmail { get; set; }
    [DataMember] public string? Content { get; set; }
    [DataMember] public DateTime PostedAt { get; set; }
    [DataMember] public bool IsApproved { get; set; }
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
    [DataMember] public int ArticleId { get; set; }
    [DataMember] public string? AuthorName { get; set; }
    [DataMember] public string? AuthorEmail { get; set; }
    [DataMember] public string? Content { get; set; }
}
