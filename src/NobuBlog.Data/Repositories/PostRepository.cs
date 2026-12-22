using Microsoft.EntityFrameworkCore;
using NobuBlog.Core.Domain.Content;
using NobuBlog.Core.Repositories;
using NobuBlog.Core.SeedWorks;
using NobuBlog.Data.SeedWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NobuBlog.Data.Repositories
{
    public class PostRepository : RepositoryBase<Post, Guid>,IPostRepository
    {
        public PostRepository(NobuBlogContext context) : base(context)
        { 

        }
        public Task<List<Post>> GetPopularPostAsync(int count)
        {
            return _context.Posts.OrderByDescending(p => p.ViewCount).Take(count).ToListAsync();
        }
    }
}
