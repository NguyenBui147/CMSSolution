using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace NobuBlog.Core.Domain.Content
{
    [Table("PostInSeries")]
    public class PostInSeries
    {
        public Guid PostId { get; set; }
        public Guid SeriesId { get; set; }
        public int DisplayOrder { get; set; }
    }
}