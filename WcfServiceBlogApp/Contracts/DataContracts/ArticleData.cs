using System;
using System.Runtime.Serialization;

namespace WcfServiceBlogApp.Contracts.DataContracts
{
    [DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
    public class ArticleData
    {
        [DataMember(Order = 1)] public int Id { get; set; }
        [DataMember(Order = 2)] public string Title { get; set; }
        [DataMember(Order = 3)] public string Summary { get; set; }
        [DataMember(Order = 4)] public string Content { get; set; }
        [DataMember(Order = 5)] public int AuthorId { get; set; }
        [DataMember(Order = 6)] public string AuthorName { get; set; }
        [DataMember(Order = 7)] public int CategoryId { get; set; }
        [DataMember(Order = 8)] public string CategoryName { get; set; }
        [DataMember(Order = 9)] public DateTime PublishedAt { get; set; }
        [DataMember(Order = 10)] public bool IsPublished { get; set; }
    }
}
