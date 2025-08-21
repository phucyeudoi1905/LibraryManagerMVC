using System.Linq;
using LIBRARYMANAGERMVC_2213795.Data.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LIBRARYMANAGERMVC_2213795.Web.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public IActionResult Index()
        {
            var categories = _categoryRepository.GetAll()
                .Select(c => new CategoryListItem
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    BookCount = c.Books.Count
                })
                .ToList();
            return View(categories);
        }

        public class CategoryListItem
        {
            public int CategoryId { get; set; }
            public string CategoryName { get; set; } = string.Empty;
            public int BookCount { get; set; }
        }
    }
}


