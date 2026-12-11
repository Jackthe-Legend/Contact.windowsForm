using System.ComponentModel.DataAnnotations;

namespace project.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "نام و نام خانوادگی را وارد کنید")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "شماره موبایل را وارد کنید")]
        [Phone(ErrorMessage = "شماره موبایل معتبر نیست")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "رمز عبور را وارد کنید")]
        [MinLength(6, ErrorMessage = "رمز عبور باید حداقل ۶ کاراکتر باشد")]
        public string Password { get; set; }
    }
}