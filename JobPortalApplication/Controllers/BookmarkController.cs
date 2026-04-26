using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using JobPortalApplication.Data;
using JobPortalApplication.Models;

namespace JobPortalApplication.Controllers
{
    public class BookmarkController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookmarkController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult AddBookmark(int jobId)
        {
            List<int> bookmarks = GetBookmarkedJobs();

            if (!bookmarks.Contains(jobId))
            {
                bookmarks.Add(jobId);
                SaveBookmarkedJobs(bookmarks);
                return Json(new { success = true, message = "Job bookmarked successfully!" });
            }

            return Json(new { success = false, message = "Job already bookmarked!" });
        }

        public IActionResult RemoveBookmark(int jobId)
        {
            List<int> bookmarks = GetBookmarkedJobs();

            if (bookmarks.Contains(jobId))
            {
                bookmarks.Remove(jobId);
                SaveBookmarkedJobs(bookmarks);
                return Json(new { success = true, message = "Bookmark removed successfully!" });
            }

            return Json(new { success = false, message = "Bookmark not found!" });
        }

        public IActionResult MyBookmarks()
        {
            List<int> bookmarks = GetBookmarkedJobs();
            var jobs = _context.JobDetails.Where(job => bookmarks.Contains(job.Id)).ToList();

            return View(jobs);
        }

        private List<int> GetBookmarkedJobs()
        {
            var bookmarkJson = HttpContext.Session.GetString("Bookmarks");
            return bookmarkJson != null ? JsonConvert.DeserializeObject<List<int>>(bookmarkJson) : new List<int>();
        }

        private void SaveBookmarkedJobs(List<int> bookmarks)
        {
            HttpContext.Session.SetString("Bookmarks", JsonConvert.SerializeObject(bookmarks));
        }
    }
}
