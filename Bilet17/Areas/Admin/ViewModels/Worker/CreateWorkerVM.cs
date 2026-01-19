using Bilet17.Models;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bilet17.Areas.Admin.ViewModels.Worker
{
    public class CreateWorkerVM
    {
        [Required(ErrorMessage = "Name is required")]
        public string FullName { get; set; }

        [Required]
        [Range(18, 100, ErrorMessage = "Age must be in this range")]
        public int Age { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public int DesignationId { get; set; }
        public List<Designation> Designations { get; set; } = new List<Designation>();

        [Required(ErrorMessage = "Photo is nesesarry")]
        public IFormFile ImageFile { get; set; }
    }
}