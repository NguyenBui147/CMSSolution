using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace NobuBlog.Core.Domain.Content
{
    [Table("PostTags")]
    public class PostTag
    {
        public Guid PostId { get; set; }
        public Guid TagId { get; set; }
    }
}
