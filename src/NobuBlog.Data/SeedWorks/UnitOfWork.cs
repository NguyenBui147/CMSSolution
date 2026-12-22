using NobuBlog.Core.SeedWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NobuBlog.Data.SeedWorks
{   
    public class UnitOfWork : IUnitOfWork
    {
        private readonly NobuBlogContext _context;

        public UnitOfWork(NobuBlogContext context)
        {
            _context = context;
        }
        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }
        // public void Dispose()
        // {
        //     _context.Dispose();
        // }
    }
}
