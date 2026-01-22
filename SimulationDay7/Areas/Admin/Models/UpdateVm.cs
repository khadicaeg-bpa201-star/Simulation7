namespace SimulationDay7.Areas.Admin.Models
{
    public class UpdateVm
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Job { get; set; }
        public string Image { get; set; }
        public IFormFile? Photo {  get; set; }
    }
}
