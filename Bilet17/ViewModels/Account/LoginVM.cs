namespace Bilet17.ViewModels.Account
{
    public class LoginVM
    {
        public string UserNameOrEmail { get; set; }
        public string Password { get; set; }
        public bool IsPersisted { get; set; } // Для "Запомнить меня"
    }
}
