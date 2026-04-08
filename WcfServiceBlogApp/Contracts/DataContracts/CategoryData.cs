using System.Runtime.Serialization;

namespace WcfServiceBlogApp.Contracts.DataContracts
{
    [DataContract(Namespace = "http://WcfServiceBlogApp/Contracts")]
    public class CategoryData
    {
        [DataMember(Order = 1)] public int Id { get; set; }
        [DataMember(Order = 2)] public string Name { get; set; }
        [DataMember(Order = 3)] public string Description { get; set; }
        [DataMember(Order = 4)] public string Slug { get; set; }
    }
}
