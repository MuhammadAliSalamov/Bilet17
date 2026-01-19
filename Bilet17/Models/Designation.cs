using Bilet17.Models.Base;

namespace Bilet17.Models
{
    public class Designation : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public List<Worker> workers { get; set; } = new List<Worker>();
    }
}
