using System;

using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NobuBlog.Core.Domain.Identity
{
    [Table("AppUsers")]
    public class AppUser : IdentityUser<Guid>
    {
        [Required]
        [MaxLength(250)]
        public string FullName { get; set; } = null!;
        [MaxLength(500)]
        public string? Avatar { get; set; }
        [MaxLength(500)]
        public string? Description { get; set; }
        [MaxLength(128)]
        public string? Source { get; set; }
        [MaxLength(250)]
        public string? Tags { get; set; }
        [MaxLength(160)]
        public string? SeoDescription { get; set; }
        public int ViewCount { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? DateModified { get; set; }
    }
}