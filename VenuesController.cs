using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CloudEventEase.Models;
using Azure.Storage.Blobs;

namespace CloudEventEase.Controllers
{
    public class VenuesController : Controller
    {
        private readonly CloudDbContext _context;
        private readonly BlobServiceClient _blobServiceClient;

        public VenuesController(CloudDbContext context, BlobServiceClient blobServiceClient)
        {
            _context = context;
            _blobServiceClient = blobServiceClient;
        }

        // GET: Venues
        public async Task<IActionResult> Index()
        {
            return View(await _context.Venues.ToListAsync());
        }

        // GET: Venues/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venue = await _context.Venues
                .FirstOrDefaultAsync(m => m.VenueId == id);
            if (venue == null)
            {
                return NotFound();
            }

            return View(venue);
        }

        // GET: Venues/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Venues/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("VenueId,VenueName,Location,Capacity,ImageFile")] VenueViewModel venue)
        
        {
            var file = venue.ImageFile;
            var imageUrl = string.Empty;

            // Validation
            if (file.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError("", "Max 5MB allowed");
            }

            var allowed = new[] { ".jpg", ".png" };
            var ext = Path.GetExtension(file.FileName).ToLower();

            if (!allowed.Contains(ext))
            {
                ModelState.AddModelError("", "Invalid file type");
            }

            if (ModelState.IsValid)
            {
                if (file.Length != 0)
                {
                    imageUrl = SaveImageToBlobStorage(file);
                }

                var newVenue = new Venue
                {
                    VenueId = venue.VenueId,
                    VenueName = venue.VenueName,
                    Location = venue.Location,
                    Capacity = venue.Capacity,
                    ImageUrl = imageUrl
                };

                _context.Add(newVenue);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }



            return View(venue);
        }

        private String? SaveImageToBlobStorage(IFormFile imageFile)
        {
            try
            {
                var containerClient = _blobServiceClient.GetBlobContainerClient("venue-images");
                containerClient.CreateIfNotExists();
                var blobClient = containerClient.GetBlobClient(Guid.NewGuid().ToString()
                    + System.IO.Path.GetExtension(imageFile.FileName));
                using (var stream = imageFile.OpenReadStream())
                {
                    blobClient.Upload(stream);
                }

                return blobClient.Uri.ToString();
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        // GET: People/Edit/5
        

        // POST: Venues/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("VenueId,VenueName,Location,Capacity,ImageFile")] VenueViewModel venue)
        {
            if (id != venue.VenueId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(venue);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VenueExists(venue.VenueId))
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
            return View(venue);
        }

        // GET: Venues/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venue = await _context.Venues
                .FirstOrDefaultAsync(m => m.VenueId == id);
            if (venue == null)
            {
                return NotFound();
            }

            return View(venue);
        }

        // POST: Venues/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var venue = await _context.Venues.FindAsync(id);

            if (venue == null)
            {
                TempData["Error"] = "Venue not found.";
                return RedirectToAction(nameof(Index));
            }

            // CHECK IF VENUE IS USED IN BOOKINGS
            bool hasBookings = await _context.Bookings
                .AnyAsync(b => b.VenueId == id);

            if (hasBookings)
            {
                TempData["Error"] = "Cannot delete this venue because it is linked to existing bookings.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.Venues.Remove(venue);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Venue deleted successfully.";
            }
            catch (Exception)
            {
                TempData["Error"] = "An error occurred while deleting the venue.";
            }

            return RedirectToAction(nameof(Index));

        }

        private bool VenueExists(int id)
        {
            return _context.Venues.Any(e => e.VenueId == id);
        }
    }
}
