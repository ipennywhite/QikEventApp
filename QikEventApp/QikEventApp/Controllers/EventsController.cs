using Common.Interfaces;
using Common.Models;
using Microsoft.AspNetCore.Mvc;
using QikEventApp.Services.DocumentGeneration;

namespace QikEventApp.Controllers
{
    /// <summary>
    /// Handles event catalogue browsing, event creation, session creation,
    /// and PDF document generation for events.
    /// </summary>
    public class EventsController : Controller
    {
        /// <summary>
        /// Gets the event repository for data access.
        /// </summary>
        private readonly IEventRepository _eventRepository;
        private readonly IWebHostEnvironment _environment;

        /// <summary>
        /// Constructor injection of IEventRepository so data access stays abstracted.
        /// </summary>
        public EventsController(IEventRepository eventRepository, IWebHostEnvironment environment)
        {
            _eventRepository = eventRepository;
            _environment = environment;
        }

        // GET: /Events
        public IActionResult Index() //
        {
            var events = _eventRepository.GetEvents().ToList();
            return View(events);
        }

        // GET: /Events/Details/5
        public IActionResult Details(int id)
        {
            var eventItem = _eventRepository.GetEventById(id);
            if (eventItem == null)
            {
                return NotFound();
            }

            return View(eventItem);
        }

        // GET: /Events/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Events/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Event eventItem, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    string imagesFolder = Path.Combine(_environment.WebRootPath, "images");
                    Directory.CreateDirectory(imagesFolder);

                    string uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(imageFile.FileName)}";
                    string fullPath = Path.Combine(imagesFolder, uniqueFileName);

                    using var stream = new FileStream(fullPath, FileMode.Create);
                    imageFile.CopyTo(stream);

                    eventItem.ImagePath = $"/images/{uniqueFileName}";
                }

                _eventRepository.AddEvent(eventItem);
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Please correct the errors and try again.");
            }

            return View(eventItem);
        }

        // GET: /Events/AddSession?eventId=5
        public IActionResult AddSession(int eventId)
        {
            var session = new Session
            {
                EventId = eventId,
                StartTime = DateTime.Now,
                EndTime = DateTime.Now.AddHours(1)
            };

            return View(session);
        }

        // POST: /Events/AddSession
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddSession(Session session)
        {
            if (ModelState.IsValid)
            {
                _eventRepository.AddSession(session);
                return RedirectToAction(nameof(Details), new { id = session.EventId });
            }

            return View(session);
        }

        // POST: /Events/GenerateDocument
        // Single action for Poster and Programme generation using [FromServices] method injection.
        // Concrete generators and poster layout strategies are never instantiated here.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GenerateDocument(
            int eventId,
            string documentType,
            string? layout,
            [FromServices] DocumentGenerationService documentGenerationService) // Inject the document generation service
        {
            var eventItem = _eventRepository.GetEventById(eventId);
            if (eventItem == null)
            {
                return NotFound();
            }

            // Generate the requested PDF using Factory (documentType) and Strategy (layout)
            byte[] pdfBytes = documentGenerationService.GenerateDocument(eventItem, documentType, layout);

            string safeTitle = string.Concat(eventItem.Title.Where(c => !Path.GetInvalidFileNameChars().Contains(c)))
                .Replace(' ', '_');
            string fileName = $"{safeTitle}_{documentType}.pdf";

            // Delegate delivery/storage to the configured IDocumentStorage implementation
            string storageResult = documentGenerationService.SaveDocument(pdfBytes, fileName);

            // HostedDocumentStorage returns a relative URL (e.g., "/generated-docs/...");
            // NoSaveDocumentStorage returns a Base64 string, so we return a downloadable PDF file.
            if (storageResult.StartsWith("/"))
            {
                return Redirect(storageResult);
            }

            return File(pdfBytes, "application/pdf", fileName);
        }
    }
}