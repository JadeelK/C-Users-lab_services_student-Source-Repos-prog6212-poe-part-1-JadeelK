using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CMCS.Data;
using CMCS.Models;

namespace CMCS.Controllers
{
    public class SupportingDocumentsController : Controller
    {
        private readonly CmcsDbContext _context;

        public SupportingDocumentsController(CmcsDbContext context)
        {
            _context = context;
        }

        // GET: SupportingDocuments
        public async Task<IActionResult> Index()
        {
            var cmcsDbContext = _context.SupportingDocuments.Include(s => s.Claim);
            return View(await cmcsDbContext.ToListAsync());
        }

        // GET: SupportingDocuments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var supportingDocument = await _context.SupportingDocuments
                .Include(s => s.Claim)
                .FirstOrDefaultAsync(m => m.DocId == id);
            if (supportingDocument == null)
            {
                return NotFound();
            }

            return View(supportingDocument);
        }

        // GET: SupportingDocuments/Create
        public IActionResult Create()
        {
            ViewData["ClaimId"] = new SelectList(_context.Claims, "ClaimId", "ClaimId");
            return View();
        }

        // POST: SupportingDocuments/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DocId,ClaimId,FileName,FilePath,UploadedAt")] SupportingDocument supportingDocument)
        {
            if (ModelState.IsValid)
            {
                _context.Add(supportingDocument);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ClaimId"] = new SelectList(_context.Claims, "ClaimId", "ClaimId", supportingDocument.ClaimId);
            return View(supportingDocument);
        }

        // GET: SupportingDocuments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var supportingDocument = await _context.SupportingDocuments.FindAsync(id);
            if (supportingDocument == null)
            {
                return NotFound();
            }
            ViewData["ClaimId"] = new SelectList(_context.Claims, "ClaimId", "ClaimId", supportingDocument.ClaimId);
            return View(supportingDocument);
        }

        // POST: SupportingDocuments/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DocId,ClaimId,FileName,FilePath,UploadedAt")] SupportingDocument supportingDocument)
        {
            if (id != supportingDocument.DocId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(supportingDocument);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SupportingDocumentExists(supportingDocument.DocId))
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
            ViewData["ClaimId"] = new SelectList(_context.Claims, "ClaimId", "ClaimId", supportingDocument.ClaimId);
            return View(supportingDocument);
        }

        // GET: SupportingDocuments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var supportingDocument = await _context.SupportingDocuments
                .Include(s => s.Claim)
                .FirstOrDefaultAsync(m => m.DocId == id);
            if (supportingDocument == null)
            {
                return NotFound();
            }

            return View(supportingDocument);
        }

        // POST: SupportingDocuments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var supportingDocument = await _context.SupportingDocuments.FindAsync(id);
            if (supportingDocument != null)
            {
                _context.SupportingDocuments.Remove(supportingDocument);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SupportingDocumentExists(int id)
        {
            return _context.SupportingDocuments.Any(e => e.DocId == id);
        }
    }
}
