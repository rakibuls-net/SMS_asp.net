using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentMSA.Data;
using StudentMSA.Models;

namespace StudentMSA.Controllers
{
    public class StdDeptAsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StdDeptAsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: StdDeptAs
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.StdDeptAs.Include(s => s.Dept).Include(s => s.Student);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: StdDeptAs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stdDeptAs = await _context.StdDeptAs
                .Include(s => s.Dept)
                .Include(s => s.Student)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (stdDeptAs == null)
            {
                return NotFound();
            }

            return View(stdDeptAs);
        }

        // GET: StdDeptAs/Create
        public IActionResult Create()
        {
            ViewData["DeptId"] = new SelectList(_context.Dept, "Id", "Name");
            ViewData["StudentId"] = new SelectList(_context.Student, "Id", "Name");
            return View();
        }

        // POST: StdDeptAs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,StudentId,DeptId")] StdDeptAs stdDeptAs)
        {
            if (ModelState.IsValid)
            {
                _context.Add(stdDeptAs);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DeptId"] = new SelectList(_context.Dept, "Id", "Id", stdDeptAs.DeptId);
            ViewData["StudentId"] = new SelectList(_context.Student, "Id", "Id", stdDeptAs.StudentId);
            return View(stdDeptAs);
        }

        // GET: StdDeptAs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stdDeptAs = await _context.StdDeptAs.FindAsync(id);
            if (stdDeptAs == null)
            {
                return NotFound();
            }
            ViewData["DeptId"] = new SelectList(_context.Dept, "Id", "Id", stdDeptAs.DeptId);
            ViewData["StudentId"] = new SelectList(_context.Student, "Id", "Id", stdDeptAs.StudentId);
            return View(stdDeptAs);
        }

        // POST: StdDeptAs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StudentId,DeptId")] StdDeptAs stdDeptAs)
        {
            if (id != stdDeptAs.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(stdDeptAs);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StdDeptAsExists(stdDeptAs.Id))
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
            ViewData["DeptId"] = new SelectList(_context.Dept, "Id", "Id", stdDeptAs.DeptId);
            ViewData["StudentId"] = new SelectList(_context.Student, "Id", "Id", stdDeptAs.StudentId);
            return View(stdDeptAs);
        }

        // GET: StdDeptAs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stdDeptAs = await _context.StdDeptAs
                .Include(s => s.Dept)
                .Include(s => s.Student)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (stdDeptAs == null)
            {
                return NotFound();
            }

            return View(stdDeptAs);
        }

        // POST: StdDeptAs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var stdDeptAs = await _context.StdDeptAs.FindAsync(id);
            if (stdDeptAs != null)
            {
                _context.StdDeptAs.Remove(stdDeptAs);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool StdDeptAsExists(int id)
        {
            return _context.StdDeptAs.Any(e => e.Id == id);
        }
    }
}
