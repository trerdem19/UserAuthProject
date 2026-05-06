using System.ComponentModel.DataAnnotations;
namespace UserAuthProject.ViewModels {
    public class RegisterViewModel {
        [Required(ErrorMessage = "Kullanıcı adı zorunludur.")] public string Username { get; set; }
        [Required(ErrorMessage = "Email zorunludur.")] [EmailAddress] public string Email { get; set; }
        [Required(ErrorMessage = "Şifre zorunludur.")] [DataType(DataType.Password)] public string Password { get; set; }
        [Required(ErrorMessage = "Şifre tekrarı zorunludur.")] [DataType(DataType.Password)] [Compare("Password")] public string ConfirmPassword { get; set; }
    }
}
