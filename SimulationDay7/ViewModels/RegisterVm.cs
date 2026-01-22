using System.ComponentModel.DataAnnotations;

namespace SimulationDay7.ViewModels
{
    public class RegisterVm
    {
        [MinLength(3,ErrorMessage ="qisadir")]
        [MaxLength(30,ErrorMessage ="uzundur")]
        public string Name { get; set; }

        public string UserName { get; set; }

        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [DataType(DataType.Password)]
        public int Password {  get; set; }

        [DataType(DataType.Password)]
        [Compare(nameof(Password))]
        public int ConfirmPassword { get; set; }
    }
}
