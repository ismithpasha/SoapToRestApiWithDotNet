using System;

namespace WcfServiceBlogApp.Domain.Entities
{
    public class Comment
    {
        public int Id { get; set; }
        public int ArticleId { get; set; }
        public string AuthorName { get; set; }
        public string AuthorEmail { get; set; }
        public string Content { get; set; }
        public DateTime PostedAt { get; set; }
        public bool IsApproved { get; set; }
    }
}
