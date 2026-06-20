using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _2526_2221050363_BaiThi.Models;

namespace _2526_2221050363_BaiThi.Controllers
{
    public class phongbanController : Controller
    {
        private readonly ApplicationDbContext _context;
        public phongbanController(ApplicationDbContext context)
        {
            _context = context;
        }
            public IActionResult Index()
        {
            var danhSach = _context.phongban.ToList(); 
            return View(danhSach);
        } public IActionResult Delete(int id)
        {
            var phongban = _context.phongban.Find(id); 
            if (phongban != null)
            {
                _context.phongban.Remove(phongban); 
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        
    }
    }}
