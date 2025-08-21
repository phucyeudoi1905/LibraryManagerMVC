using System.Collections.Generic;
using LIBRARYMANAGERMVC_2213795.Data.Entities;

namespace LIBRARYMANAGERMVC_2213795.Data.Repositories
{
    public interface ICategoryRepository
    {
        List<Category> GetAll();
        Category? GetById(int id);
    }
}


