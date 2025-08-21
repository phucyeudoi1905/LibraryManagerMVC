using LIBRARYMANAGERMVC_2213795.Data.Entities;
using LIBRARYMANAGERMVC_2213795.Data.Repositories;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;

namespace LIBRARYMANAGERMVC_2213795.Web.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookRepository _bookRepository;
        private readonly ICategoryRepository _categoryRepository;

        public BookController(IBookRepository bookRepository, ICategoryRepository categoryRepository)
        {
            _bookRepository = bookRepository;
            _categoryRepository = categoryRepository;
        }

        public IActionResult Index(int? categoryId)
        {
            var books = categoryId.HasValue
                ? _bookRepository.GetByCategory(categoryId.Value)
                : _bookRepository.GetAll();
            ViewBag.Categories = new SelectList(_categoryRepository.GetAll(), "CategoryId", "CategoryName", categoryId);
            return View(books);
        }

        public IActionResult Details(int id)
        {
            var book = _bookRepository.GetById(id);
            if (book == null) return NotFound();
            return View(book);
        }

        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(_categoryRepository.GetAll(), "CategoryId", "CategoryName");
            return View(new Book());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Book book)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(_categoryRepository.GetAll(), "CategoryId", "CategoryName", book.CategoryId);
                return View(book);
            }
            _bookRepository.Insert(book);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var book = _bookRepository.GetById(id);
            if (book == null) return NotFound();
            ViewBag.Categories = new SelectList(_categoryRepository.GetAll(), "CategoryId", "CategoryName", book.CategoryId);
            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Book book)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(_categoryRepository.GetAll(), "CategoryId", "CategoryName", book.CategoryId);
                return View(book);
            }
            _bookRepository.Update(book);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var book = _bookRepository.GetById(id);
            if (book == null) return NotFound();
            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _bookRepository.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}


