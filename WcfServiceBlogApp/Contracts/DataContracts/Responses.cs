using System.Collections.Generic;
using System.Runtime.Serialization;

namespace WcfServiceBlogApp.Contracts.DataContracts
{
    [DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
    public class ServiceResult
    {
        [DataMember(Order = 1)] public bool Success { get; set; }
        [DataMember(Order = 2)] public string Message { get; set; }
    }

    [DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
    public class ArticleResponse : ServiceResult
    {
        [DataMember(Order = 3)] public ArticleData Article { get; set; }
    }

    [DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
    public class ArticleListResponse : ServiceResult
    {
        [DataMember(Order = 3)] public List<ArticleData> Articles { get; set; }
    }

    [DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
    public class AuthorResponse : ServiceResult
    {
        [DataMember(Order = 3)] public AuthorData Author { get; set; }
    }

    [DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
    public class AuthorListResponse : ServiceResult
    {
        [DataMember(Order = 3)] public List<AuthorData> Authors { get; set; }
    }

    [DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
    public class CategoryResponse : ServiceResult
    {
        [DataMember(Order = 3)] public CategoryData Category { get; set; }
    }

    [DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
    public class CategoryListResponse : ServiceResult
    {
        [DataMember(Order = 3)] public List<CategoryData> Categories { get; set; }
    }

    [DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
    public class CommentResponse : ServiceResult
    {
        [DataMember(Order = 3)] public CommentData Comment { get; set; }
    }

    [DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
    public class CommentListResponse : ServiceResult
    {
        [DataMember(Order = 3)] public List<CommentData> Comments { get; set; }
    }
}
