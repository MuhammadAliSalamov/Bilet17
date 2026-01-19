using Bilet17.Areas.Admin.ViewModels.Desigtaion;
using Bilet17.Areas.Admin.ViewModels.Worker;
using Bilet17.DAL;
using Bilet17.Models;
using Bilet17.Utilities.Enums;
using Bilet17.Utilities.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bilet17.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize("Admin")]
    public class WorkerController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        public WorkerController (AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task <IActionResult> Index()
        {
            List<Worker> workers = await _context.workers.Include(w=> w.Designation).ToListAsync();
            return View(workers);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            CreateWorkerVM createWorkerVM = new CreateWorkerVM
            {
                Designations = await _context.designations.ToListAsync()
            };
            return View(createWorkerVM);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateWorkerVM createWorkerVM)
        {
            if (!ModelState.IsValid)
            {
                createWorkerVM.Designations = await _context.designations.ToListAsync();
                return View(createWorkerVM);
            }

            if (createWorkerVM.ImageFile == null)
            {
                ModelState.AddModelError("ImageFile", "Image is required");
                createWorkerVM.Designations = await _context.designations.ToListAsync();
                return View(createWorkerVM);
            }

            if (createWorkerVM.ImageFile.ValidateType("image/"))
            {
                ModelState.AddModelError("ImageFile", "Please select image file type");
                createWorkerVM.Designations = await _context.designations.ToListAsync();
                return View(createWorkerVM);
            }

            if (createWorkerVM.ImageFile.ValidateSize(FileSize.KB, 2048))
            {
                ModelState.AddModelError("ImageFile", "Image size must be max 2MB");
                createWorkerVM.Designations = await _context.designations.ToListAsync();
                return View(createWorkerVM);
            }

            Worker worker = new Worker()
            {
                FullName = createWorkerVM.FullName,
                Age = createWorkerVM.Age,
                Email = createWorkerVM.Email,
                DesignationId = createWorkerVM.DesignationId,
                Image = await createWorkerVM.ImageFile.CreateFile(_env.WebRootPath, "assets", "images")
            };

            await _context.workers.AddAsync(worker);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var worker = await _context.workers.FindAsync(id);
            if (worker == null) return NotFound();

            UpdateWorkerVM updateWorker = new UpdateWorkerVM
            {
                Id = worker.Id,
                FullName = worker.FullName,
                Age = worker.Age,
                DesignationId = worker.DesignationId,
                Image = worker.Image,
                Designations = await _context.designations.ToListAsync()
            };
            return View(updateWorker);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateWorkerVM updateWorker)
        {
            if (!ModelState.IsValid)
            {
                updateWorker.Designations = await _context.designations.ToListAsync();
                return View(updateWorker);
            }

            Worker worker = await _context.workers.FindAsync(updateWorker.Id);
            if (worker == null) return NotFound();

            if (updateWorker.ImageFile != null)
            {
                if (!updateWorker.ImageFile.ValidateType("image/"))
                {
                    ModelState.AddModelError("ImageFile", "Please select valid image type");
                    updateWorker.Designations = await _context.designations.ToListAsync();
                    return View(updateWorker);
                }
                if (!updateWorker.ImageFile.ValidateSize(FileSize.KB, 2048))
                {
                    ModelState.AddModelError("ImageFile", "Image size must be max 2MB");
                    updateWorker.Designations = await _context.designations.ToListAsync();
                    return View(updateWorker);
                }

                worker.Image.DeleteFile(_env.WebRootPath, "assets", "img");
                worker.Image = await updateWorker.ImageFile.CreateFile(_env.WebRootPath, "assets", "img");
            }

            worker.FullName = updateWorker.FullName;
            worker.Age = updateWorker.Age;
            worker.DesignationId = updateWorker.DesignationId;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            Worker worker = await _context.workers.FindAsync(id);
            if (worker == null) return NotFound();

            if (!string.IsNullOrEmpty(worker.Image))
            {
                worker.Image.DeleteFile(_env.WebRootPath, "assets", "img");
            }

            _context.workers.Remove(worker);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var worker = await _context.workers
                                       .Include(w => w.Designation)
                                       .FirstOrDefaultAsync(p => p.Id == id);
            if (worker == null) return NotFound();
            return View(worker);
        }
    }
}
