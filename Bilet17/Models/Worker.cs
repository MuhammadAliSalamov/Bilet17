using System.ComponentModel.DataAnnotations.Schema;
using Bilet17.Models.Base;

namespace Bilet17.Models
{
    public class Worker : BaseEntity
    {
        public string FullName { get; set; }
        public int Age {  get; set; }
        public string Email { get; set; }
        public int DesignationId { get; set; }
        [ForeignKey ("DesignationId")]
        public Designation Designation { get; set; }
        public string Image { get ; set; }
    }
}
