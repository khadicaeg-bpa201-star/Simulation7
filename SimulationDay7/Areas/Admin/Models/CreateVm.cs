namespace SimulationDay7.Areas.Admin.Models
{
    public class CreateVm
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Job { get; set; }
        public IFormFile formFile  { get; set; }
    }
}
