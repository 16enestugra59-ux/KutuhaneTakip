using System.Linq;
using Microsoft.AspNetCore.Mvc;
using KütüphaneTakip.Models;
using Microsoft.EntityFrameworkCore;

namespace KütüphaneTakip.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetChartData()
        {
            var books = await _context.Books.ToListAsync();
            var borrowRecords = await _context.BorrowRecords.ToListAsync();

            // 1. Most Borrowed Books
            var mostBorrowed = borrowRecords
                .GroupBy(b => b.BookId)
                .Select(g => new { 
                    BookId = g.Key, 
                    Count = g.Count(),
                    Title = books.FirstOrDefault(b => b.Id == g.Key)?.Title ?? "Bilinmeyen"
                })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToList();

            // 2. Stock Status (Total vs Available)
            int totalBooks = books.Sum(b => b.TotalStock);
            int availableBooks = books.Sum(b => b.AvailableStock);
            int borrowedBooks = totalBooks - availableBooks;

            return Json(new {
                MostBorrowedLabels = mostBorrowed.Select(x => x.Title),
                MostBorrowedData = mostBorrowed.Select(x => x.Count),
                StockLabels = new[] { "Mevcut", "Ödünç Verilen" },
                StockData = new[] { availableBooks, borrowedBooks }
            });
        }
    }
}
