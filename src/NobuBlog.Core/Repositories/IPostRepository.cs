using NobuBlog.Core.Domain.Content;
using NobuBlog.Core.SeedWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NobuBlog.Core.Repositories
{
    // internal interface IPostRepository
    // {
    // }
    public interface IPostRepository : IRepository<Post, Guid>
    {
        Task<List<Post>> GetPopularPostAsync(int count);
    }
}
