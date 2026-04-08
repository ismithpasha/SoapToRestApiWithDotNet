using System.Runtime.Serialization;

namespace WcfServiceBlogApp.Contracts.DataContracts
{
    [DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
    public class CreateArticleRequest
    {
        [DataMember(Order = 1)] public string Title { get; set; }
        [DataMember(Order = 2)] public string Summary { get; set; }
        [DataMember(Order = 3)] public string Content { get; set; }
        [DataMember(Order = 4)] public int AuthorId { get; set; }
        [DataMember(Order = 5)] public int CategoryId { get; set; }
        [DataMember(Order = 6)] public bool IsPublished { get; set; }
    }

    [DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
    public class UpdateArticleRequest
    {
        [DataMember(Order = 1)] public int Id { get; set; }
        [DataMember(Order = 2)] public string Title { get; set; }
        [DataMember(Order = 3)] public string Summary { get; set; }
        [DataMember(Order = 4)] public string Content { get; set; }
        [DataMember(Order = 5)] public int CategoryId { get; set; }
        [DataMember(Order = 6)] public bool IsPublished { get; set; }
    }

    [DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
    public class CreateAuthorRequest
    {
        [DataMember(Order = 1)] public string FirstName { get; set; }
        [DataMember(Order = 2)] public string LastName { get; set; }
        [DataMember(Order = 3)] public string Email { get; set; }
        [DataMember(Order = 4)] public string Bio { get; set; }
    }

    [DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
    public class CreateCategoryRequest
    {
        [DataMember(Order = 1)] public string Name { get; set; }
        [DataMember(Order = 2)] public string Description { get; set; }
        [DataMember(Order = 3)] public string Slug { get; set; }
    }

    [DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
    public class AddCommentRequest
    {
        [DataMember(Order = 1)] public int ArticleId { get; set; }
        [DataMember(Order = 2)] public string AuthorName { get; set; }
        [DataMember(Order = 3)] public string AuthorEmail { get; set; }
        [DataMember(Order = 4)] public string Content { get; set; }
    }
}
