using System.Collections.Generic;
using LIBRARYMANAGERMVC_2213795.Data.Entities;

namespace LIBRARYMANAGERMVC_2213795.Data.Repositories
{
    public interface IBookRepository
    {
        List<Book> GetAll();
        Book? GetById(int id);
        List<Book> GetByCategory(int categoryId);
        bool Insert(Book book);
        bool Update(Book book);
        bool Delete(int id);
    }
}


