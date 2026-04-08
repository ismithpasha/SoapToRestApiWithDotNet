using System;
using System.Runtime.Serialization;

namespace WcfServiceBlogApp.Contracts.DataContracts
{
    [DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
    public class CommentData
    {
        [DataMember(Order = 1)] public int Id { get; set; }
        [DataMember(Order = 2)] public int ArticleId { get; set; }
        [DataMember(Order = 3)] public string AuthorName { get; set; }
        [DataMember(Order = 4)] public string AuthorEmail { get; set; }
        [DataMember(Order = 5)] public string Content { get; set; }
        [DataMember(Order = 6)] public DateTime PostedAt { get; set; }
        [DataMember(Order = 7)] public bool IsApproved { get; set; }
    }
}
