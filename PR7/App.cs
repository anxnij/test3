using System.Text.RegularExpressions;

namespace PR7
{
    public class AccountValidator
    {
        public bool ValidateLogin(string login)
        {
            if (string.IsNullOrEmpty(login)) { return false; }
            if (login.Length > 15) { return false; }
            return Regex.IsMatch(login, @"^[a-zA-Z]+[0-9]*$");
        }

        public bool ValidatePassword(string password)
        {
            if (string.IsNullOrEmpty(password)) { return false; }
            if (password.Length < 8) { return false; }
            return Regex.IsMatch(password, @"^(?=(.*[!\/?$&@%]){2,})(?=.*[A-Z])(?=.*[a-z]).{8,}$");
        }

        public bool ValidateEmail(string email)
        {
            return Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
        }

        public bool ValidatePhone(string phone)
        {
            if (string.IsNullOrEmpty(phone)) { return false; }
            if (phone.Length != 10) { return false; }
            return Regex.IsMatch(phone, @"^\D*\d{10}\D*$");
        }
    }
}