using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KütüphaneTakip.Models;

namespace KütüphaneTakip.Controllers
{
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BooksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Books
        public async Task<IActionResult> Index()
        {
            return View(await _context.Books.ToListAsync());
        }

        // GET: Books/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Author,ISBN,TotalStock,AvailableStock")] Book book)
        {
            if (ModelState.IsValid)
            {
                book.AvailableStock = book.TotalStock; // Initially all stock is available
                _context.Add(book);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(book);
        }

        // GET: Books/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        // POST: Books/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Author,ISBN,TotalStock,AvailableStock")] Book book)
        {
            if (id != book.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(book);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookExists(book.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(book);
        }

        // GET: Books/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Books
                .FirstOrDefaultAsync(m => m.Id == id);
            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Books/Borrow/5
        public async Task<IActionResult> Borrow(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            if (book.AvailableStock <= 0)
            {
                TempData["Error"] = "Bu kitap stokta yok.";
                return RedirectToAction(nameof(Index));
            }

            var borrowRecord = new BorrowRecord
            {
                BookId = book.Id,
                Book = book,
                BorrowDate = DateTime.Now,
                ReturnDate = DateTime.Now.AddDays(14) // 14 days loan period
            };

            return View(borrowRecord);
        }

        // POST: Books/Borrow
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Borrow([Bind("BookId,BorrowerName,BorrowDate,ReturnDate")] BorrowRecord borrowRecord)
        {
            if (ModelState.IsValid)
            {
                var book = await _context.Books.FindAsync(borrowRecord.BookId);
                if (book != null && book.AvailableStock > 0)
                {
                    book.AvailableStock--;
                    _context.Update(book);
                    
                    _context.Add(borrowRecord);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }
            return View(borrowRecord);
        }

        // GET: Books/Return/5
        public async Task<IActionResult> Return(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var records = await _context.BorrowRecords
                .Include(b => b.Book)
                .Where(b => b.BookId == id && !b.IsReturned)
                .ToListAsync();

            if (!records.Any())
            {
                TempData["Error"] = "Bu kitap için aktif ödünç alma kaydı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            return View(records);
        }

        // POST: Books/ReturnBook/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReturnBook(int recordId)
        {
            var record = await _context.BorrowRecords.Include(b => b.Book).FirstOrDefaultAsync(b => b.Id == recordId);
            if (record != null && !record.IsReturned)
            {
                record.IsReturned = true;
                if(record.Book != null)
                {
                    record.Book.AvailableStock++;
                    _context.Update(record.Book);
                }
                _context.Update(record);
                await _context.SaveChangesAsync();
            }
            
            if(record?.BookId != null)
                return RedirectToAction("Index");

            return RedirectToAction(nameof(Index));
        }


        private bool BookExists(int id)
        {
            return _context.Books.Any(e => e.Id == id);
        }
    }
}
