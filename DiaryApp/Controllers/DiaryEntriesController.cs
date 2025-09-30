using DiaryApp.Data;
using DiaryApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace DiaryApp.Controllers
{
    public class DiaryEntriesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public DiaryEntriesController (ApplicationDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            List<DiaryEntry> objDiaryEntryList = _db.DiaryEntries.ToList(); // DiaryEntries is DbSet
            return View(objDiaryEntryList);
        }
        public IActionResult Create() 
        { 
            return View();
        
        }
        [HttpPost]
        public IActionResult Create(DiaryEntry obj)
        {
            if (obj != null && obj.Title.Length < 3)
            {
                ModelState.AddModelError("Title", "Title is too short");
            }

            if (ModelState.IsValid) 
            {
                _db.DiaryEntries.Add(obj);
                _db.SaveChanges();
                return RedirectToAction("Index"); // return to the index of current controller
            }

            return View(obj);

        }
        [HttpGet] // we can skip writing this 
        public IActionResult Edit(int? Id)
        {
            if (Id == null || Id == 0) 
            { 
                return NotFound();
            }
            DiaryEntry? diaryEntry = _db.DiaryEntries.Find(Id);

            if (diaryEntry == null)
            {
                return NotFound();
            }
            return View(diaryEntry);
        }

        [HttpPost]
        public IActionResult Edit(DiaryEntry obj)
        {
            if (obj != null && obj.Title.Length < 3)
            {
                ModelState.AddModelError("Title", "Title is too short");
            }

            if (ModelState.IsValid)
            {
                _db.DiaryEntries.Update(obj);
                _db.SaveChanges();
                return RedirectToAction("Index"); // return to the index of current controller
            }

            return View(obj);

        }

        [HttpGet] // we can skip writing this 
        public IActionResult Delete(int? Id)
        {
            if (Id == null || Id == 0)
            {
                return NotFound();
            }
            DiaryEntry? diaryEntry = _db.DiaryEntries.Find(Id);

            if (diaryEntry == null)
            {
                return NotFound();
            }
            return View(diaryEntry);
        }
        [HttpPost]
        public IActionResult Delete(DiaryEntry obj)
        {
            _db.DiaryEntries.Remove(obj); // remove the diary entry from the database
            _db.SaveChanges();
            return RedirectToAction("Index");
            
        }
    }
}
