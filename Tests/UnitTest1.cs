using Newtonsoft.Json.Bson;
using PR7;

namespace Tests
{
    [TestFixture]
    public class Tests
    {

        private AccountValidator _accountValidator;
        [SetUp]
        public void Setup()
        {
            _accountValidator = new AccountValidator();
        }

        [Test]
        public void ValidatePassword_CorrectPassword_ReturnTrue()
        {
            Assert.IsTrue(_accountValidator.ValidatePassword("Ab@$cd1e234"));
        }

        [Test]
        public void ValidatePassword_NoUpperCase_ReturnFalse()
        {
            Assert.IsFalse(_accountValidator.ValidatePassword("abcd1234"));
        }
        [Test]
        public void ValidatePassword_NoLowerCase_ReturnFalse()
        {
            Assert.IsFalse(_accountValidator.ValidatePassword("ABCD1234"));
        }
        [Test]
        public void ValidatePassword_TooShort_ReturnFalse()
        {
            Assert.IsFalse(_accountValidator.ValidatePassword("Ab12"));
        }
        [Test]
        public void ValidatePassword_CyrillicLetters_ReturnFalse()
        {
            Assert.IsFalse(_accountValidator.ValidatePassword("Пароль12345"));
        }
        [Test]
        public void ValidatePassword_OneSpecialChar_ReturnFalse()
        {
            Assert.IsFalse(_accountValidator.ValidatePassword("Abcd1234!"));
        }
        [Test]
        public void ValidatePasswordComplexity_EmptyString_ReturnFalse()
        {
            Assert.IsFalse(_accountValidator.ValidatePassword(""));
        }


        [Test]
        public void ValiddateLoginComplexity_EmptyString_ReturnFalse()
        {
            Assert.IsFalse(_accountValidator.ValidateLogin(""));
        }

        [Test]
        public void ValiddateLoginComplexity_TooLong_ReturnFalse()
        {
            Assert.IsFalse(_accountValidator.ValidateLogin("VeryVeryLongLoginName"));
        }
        [Test]
        public void ValiddateLoginComplexity_CyrillicChar_ReturnFalse()
        {
            Assert.IsFalse(_accountValidator.ValidateLogin("Админ"));
        }

        [Test]
        public void ValiddateLoginComplexity_SpecialsChar_ReturnFalse()
        {
            Assert.IsFalse(_accountValidator.ValidateLogin("Admin@123"));
        }

        [Test]
        public void ValiddateLoginComplexity_LoginWithNumberInCenter_ReturnFalse()
        {
            Assert.IsFalse(_accountValidator.ValidateLogin("Ad123min"));
        }

        [Test]
        public void ValidateLogin_ValidLoginWithLettersAndNumbers_ReturnTrue()
        {
            Assert.IsTrue(_accountValidator.ValidateLogin("Admin123"));
        }

        [Test]
        public void ValidateEmail_ValidEmail_ReturnTrue()
        {
            Assert.IsTrue(_accountValidator.ValidateEmail("petrov123@gmail.com"));
        }

        [Test]
        public void ValidateEmail_InvalidEmail_ReturnFalse()
        {
            Assert.IsFalse(_accountValidator.ValidateEmail("petrov123"));
            
        }

        [Test]
        public void ValidateEmail_InvalidEmail_ReturnFalse1()
        {
            Assert.IsFalse(_accountValidator.ValidateEmail("@no-petrov123.com"));

        }

        [Test]
        public void ValidateEmail_InvalidEmail_ReturnFalse2()
        {
            Assert.IsFalse(_accountValidator.ValidateEmail("petrof@dom."));

        }

        [Test]
        public void ValidatePhone_ValidPhone_ReturnTrue()
        {
            Assert.IsTrue(_accountValidator.ValidatePhone("9004876861"));

        }

        [Test]
        public void ValidatePhoneNumber_LessThan10Digits_ReturnFalse()
        {
            Assert.IsFalse(_accountValidator.ValidatePhone("12345"));
        }

        [Test]
        public void ValidatePhoneNumber_MoreThan10Digits_ReturnFalse()
        {
            Assert.IsFalse(_accountValidator.ValidatePhone("123456789012"));
        }

        [Test]
        public void ValidatePhoneNumber_ContainsLetters_ReturnFalse()
        {
            Assert.IsFalse(_accountValidator.ValidatePhone("123ABC4567"));
        }

        [Test]
        public void ValidatePhoneNumber_EmptyString_ReturnFalse()
        {
            Assert.IsFalse(_accountValidator.ValidatePhone(""));
        }
    }
}

