using System.Collections.Generic;
using System.Linq;
using LIBRARYMANAGERMVC_2213795.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LIBRARYMANAGERMVC_2213795.Data.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDbContext _context;

        public BookRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Book> GetAll()
        {
            return _context.Books.Include(b => b.Category).OrderBy(b => b.Title).ToList();
        }

        public Book? GetById(int id)
        {
            return _context.Books.Include(b => b.Category).FirstOrDefault(b => b.BookId == id);
        }

        public List<Book> GetByCategory(int categoryId)
        {
            return _context.Books.Include(b => b.Category).Where(b => b.CategoryId == categoryId).OrderBy(b => b.Title).ToList();
        }

        public bool Insert(Book book)
        {
            _context.Books.Add(book);
            return _context.SaveChanges() > 0;
        }

        public bool Update(Book book)
        {
            _context.Books.Update(book);
            return _context.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var existing = _context.Books.Find(id);
            if (existing == null) return false;
            _context.Books.Remove(existing);
            return _context.SaveChanges() > 0;
        }
    }
}


