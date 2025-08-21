using System.Collections.Generic;
using System.Linq;
using LIBRARYMANAGERMVC_2213795.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LIBRARYMANAGERMVC_2213795.Data.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;

        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Category> GetAll()
        {
            return _context.Categories.Include(c => c.Books).OrderBy(c => c.CategoryName).ToList();
        }

        public Category? GetById(int id)
        {
            return _context.Categories.Include(c => c.Books).FirstOrDefault(c => c.CategoryId == id);
        }
    }
}


