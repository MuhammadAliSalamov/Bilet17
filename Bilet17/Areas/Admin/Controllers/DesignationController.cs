using Microsoft.AspNetCore.Mvc;
using Bilet17.DAL;
using Bilet17.Models;
using Microsoft.EntityFrameworkCore;
using Bilet17.Areas.Admin.ViewModels;
using Bilet17.Areas.Admin.ViewModels.Desigtaion;
using Microsoft.AspNetCore.Authorization;

namespace Bilet17.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize("Admin")]
    public class DesignationController : Controller
    {

        private readonly AppDbContext _context;
        public DesignationController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            List<Designation> designations = await _context.designations.ToListAsync();
            return View(designations);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateDesignationVM createDesignationVm)
        {
            if (!ModelState.IsValid)
            {
                return View(createDesignationVm);
            }

            Designation designation = new Designation
            {
                Name = createDesignationVm.Name,
                Description = createDesignationVm.Description,
            };
            await _context.AddAsync(designation);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int Id)
        {
            Designation designation = await _context.designations.FindAsync(Id);
            UpdateDesignationVM updateDesignationVM = new UpdateDesignationVM
            {
                Name = designation.Name
                ,Description = designation.Description
            };
            return View(updateDesignationVM);  
        }
        [HttpPost]
        public async Task<IActionResult> Edit(UpdateDesignationVM updateDesignationVM)
        {
            if (updateDesignationVM == null)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return View(updateDesignationVM);
            }

            Designation designation = await _context.designations.FindAsync(updateDesignationVM.Id);

            designation.Name = updateDesignationVM.Name;
            designation.Description = updateDesignationVM.Description;

            _context.Update(designation);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int Id)
        {
            Designation designation = await _context.designations.FindAsync(Id);
            if (designation == null)
            {
                return NotFound();
            }
            _context.Remove(designation);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        
    }
}
