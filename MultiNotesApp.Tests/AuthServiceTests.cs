using Microsoft.EntityFrameworkCore;
using MultiNotesApp.Data;
using MultiNotesApp.Repositories;
using MultiNotesApp.Services;
using Org.BouncyCastle.Crypto.Generators;
using Testcontainers.PostgreSql;

namespace MultiNotesApp.Tests
{
    [TestClass]
    [DoNotParallelize]
    public class AuthServiceTests
    {
        private static PostgreSqlContainer _postgreSqlContainer;
        private AppDbContext _dbContext;
        private IAuthService _authService;

        [ClassInitialize]
        public static void ClassInitialize(TestContext context)
        {
            _postgreSqlContainer = new PostgreSqlBuilder()
                .WithDockerEndpoint("tcp://localhost:2375")
                .WithDatabase("notesdb")
                .WithUsername("postgres")
                .WithPassword("Rq489qq2cxc@")
                .WithCleanUp(true)
                .WithImage("postgres:17")
                .Build();
            _postgreSqlContainer.StartAsync().GetAwaiter().GetResult();
        }

        [ClassCleanup]
        public static void ClassCleanup()
        {
            _postgreSqlContainer.StopAsync().GetAwaiter().GetResult();
            _postgreSqlContainer.DisposeAsync().GetAwaiter().GetResult();
        }

        [TestInitialize]
        public void TestInitialize()
        {
            var connectionString = _postgreSqlContainer.GetConnectionString();
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseNpgsql(connectionString)
                .Options;
            _dbContext = new AppDbContext(options);
            _dbContext.Database.EnsureDeleted();
            _dbContext.Database.EnsureCreated();

            var userRepository = new UserRepository(_dbContext);
            _authService = new AuthService(userRepository);
        }

        [TestCleanup]
        public void TestCleanup()
        {
            _dbContext.Database.EnsureDeleted();
            _dbContext.Dispose();
        }

        [TestMethod]
        [Description("M1.1 - Регистрация с логином короче 5 символов")]
        public async Task Register_LoginTooShort_ReturnsError()
        {
            var (success, errorMessage) = await _authService.RegisterAsync("abc", "Qwerty123!abc");
            Assert.IsFalse(success, "Регистрация должна завершиться с ошибкой");
            Assert.AreEqual("Логин должен содержать от 5 до 20 символов.", errorMessage, "Ожидается сообщение об ошибке о длине логина");
        }

        [TestMethod]
        [Description("M1.2 - Регистрация с логином, содержащим недопустимые символы")]
        public async Task Register_LoginWithInvalidChars_ReturnsError()
        {
            var (success, errorMessage) = await _authService.RegisterAsync("user@123", "Qwerty123!abc");
            Assert.IsFalse(success, "Регистрация должна завершиться с ошибкой");
            Assert.AreEqual("Логин должен содержать только латинские буквы и цифры.", errorMessage, "Ожидается сообщение об ошибке о недопустимых символах");
        }

        [TestMethod]
        [Description("M1.3 - Регистрация с паролем короче 12 символов")]
        public async Task Register_PasswordTooShort_ReturnsError()
        {
            var (success, errorMessage) = await _authService.RegisterAsync("validuser", "Short1!abc");
            Assert.IsFalse(success, "Регистрация должна завершиться с ошибкой");
            Assert.AreEqual("Пароль должен содержать от 12 до 20 символов.", errorMessage, "Ожидается сообщение об ошибке о длине пароля");
        }

        [TestMethod]
        [Description("M1.4 - Регистрация с паролем без заглавных букв")]
        public async Task Register_PasswordNoUppercase_ReturnsError()
        {
            var (success, errorMessage) = await _authService.RegisterAsync("validuser", "qwerty123!abc");
            Assert.IsFalse(success, "Регистрация должна завершиться с ошибкой");
            Assert.AreEqual("Пароль должен содержать хотя бы одну заглавную букву.", errorMessage, "Ожидается сообщение об ошибке о заглавных буквах");
        }

        [TestMethod]
        [Description("M1.5 - Регистрация с паролем без строчных букв")]
        public async Task Register_PasswordNoLowercase_ReturnsError()
        {
            var (success, errorMessage) = await _authService.RegisterAsync("validuser", "QWERTY123!ABC");
            Assert.IsFalse(success, "Регистрация должна завершиться с ошибкой");
            Assert.AreEqual("Пароль должен содержать хотя бы одну строчную букву.", errorMessage, "Ожидается сообщение об ошибке о строчных буквах");
        }

        [TestMethod]
        [Description("M1.6 - Регистрация с паролем без цифр")]
        public async Task Register_PasswordNoDigits_ReturnsError()
        {
            var (success, errorMessage) = await _authService.RegisterAsync("validuser", "Qwerty!abcde");
            Assert.IsFalse(success, "Регистрация должна завершиться с ошибкой");
            Assert.AreEqual("Пароль должен содержать хотя бы одну цифру.", errorMessage, "Ожидается сообщение об ошибке о цифрах");
        }

        [TestMethod]
        [Description("M1.7 - Регистрация с паролем без специальных символов")]
        public async Task Register_PasswordNoSpecialChars_ReturnsError()
        {
            var (success, errorMessage) = await _authService.RegisterAsync("validuser", "Qwerty123abc");
            Assert.IsFalse(success, "Регистрация должна завершиться с ошибкой");
            Assert.AreEqual("Пароль должен содержать хотя бы один специальный символ (!@#$%^&*()).", errorMessage, "Ожидается сообщение об ошибке о спецсимволах");
        }

        [TestMethod]
        [Description("M1.8 - Регистрация с правильными данными")]
        public async Task Register_ValidData_Succeeds()
        {
            var (success, errorMessage) = await _authService.RegisterAsync("validuser", "Qwerty123!abc");
            Assert.IsTrue(success, "Регистрация должна быть успешной");
            Assert.IsNull(errorMessage, "Не должно быть сообщения об ошибке");

            var userCount = await _dbContext.Users.CountAsync();
            Assert.AreEqual(1, userCount, "В базе данных должна быть ровно одна запись после регистрации");

            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Login == "validuser");
            Assert.IsNotNull(user, "Пользователь должен быть добавлен в базу данных");
            Assert.AreEqual("validuser", user.Login, "Логин пользователя должен совпадать с переданным");
            Assert.IsTrue(BCrypt.Net.BCrypt.Verify("Qwerty123!abc", user.PasswordHash), "Пароль должен быть зашифрован корректно");
            Assert.IsTrue(user.Id > 0, "ID пользователя должен быть сгенерирован и больше 0");
        }

        [TestMethod]
        [Description("M1.9 - Регистрация с уже занятым логином")]
        public async Task Register_DuplicateLogin_ReturnsError()
        {
            await _authService.RegisterAsync("validuser", "Qwerty123!abc");
            var (success, errorMessage) = await _authService.RegisterAsync("validuser", "Qwerty123!def");
            Assert.IsFalse(success, "Регистрация должна завершиться с ошибкой");
            Assert.AreEqual("Логин уже занят.", errorMessage, "Ожидается сообщение об ошибке о занятом логине");
        }

        [TestMethod]
        [DataTestMethod]
        [DataRow("", "Qwerty123!abc", "Логин не может быть пустым.")]
        [DataRow("validuser", "", "Пароль не может быть пустым.")]
        [Description("M1.10 - Регистрация с пустыми полями")]
        public async Task Register_EmptyFields_ReturnsError(string login, string password, string expectedMessage)
        {
            var (success, errorMessage) = await _authService.RegisterAsync(login, password);
            Assert.IsFalse(success, "Регистрация должна завершиться с ошибкой");
            Assert.AreEqual(expectedMessage, errorMessage, "Ожидается соответствующее сообщение об ошибке для пустых полей");
        }

        [TestMethod]
        [Description("M1.11 - Регистрация с логином длиннее 20 символов")]
        public async Task Register_LoginTooLong_ReturnsError()
        {
            var (success, errorMessage) = await _authService.RegisterAsync("thisloginistoolong12345", "Qwerty123!abc");
            Assert.IsFalse(success, "Регистрация должна завершиться с ошибкой");
            Assert.AreEqual("Логин должен содержать от 5 до 20 символов.", errorMessage, "Ожидается сообщение об ошибке о длине логина");
        }

        [TestMethod]
        [Description("M1.12 - Регистрация с паролем длиннее 20 символов")]
        public async Task Register_PasswordTooLong_ReturnsError()
        {
            var (success, errorMessage) = await _authService.RegisterAsync("validuser", "Qwerty123!abcdefghijk");
            Assert.IsFalse(success, "Регистрация должна завершиться с ошибкой");
            Assert.AreEqual("Пароль должен содержать от 12 до 20 символов.", errorMessage, "Ожидается сообщение об ошибке о длине пароля");
        }

        [TestMethod]
        [Description("M2.1 - Вход с правильными данными")]
        public async Task Login_ValidData_ReturnsUser()
        {
            await _authService.RegisterAsync("validuser", "Qwerty123!abc");
            var (user, errorMessage) = await _authService.LoginAsync("validuser", "Qwerty123!abc");
            Assert.IsNotNull(user, "Метод должен вернуть объект пользователя");
            Assert.IsNull(errorMessage, "Не должно быть сообщения об ошибке");
            Assert.AreEqual("validuser", user.Login, "Логин пользователя должен совпадать");
        }

        [TestMethod]
        [Description("M2.2 - Вход с несуществующим логином")]
        public async Task Login_WrongLogin_ReturnsError()
        {
            await _authService.RegisterAsync("validuser", "Qwerty123!abc");
            var (user, errorMessage) = await _authService.LoginAsync("wronguser", "Qwerty123!abc");
            Assert.IsNull(user, "Метод не должен возвращать пользователя");
            Assert.AreEqual("Неверный логин или пароль.", errorMessage, "Ожидается сообщение об ошибке о неверных данных");
        }

        [TestMethod]
        [Description("M2.3 - Вход с неправильным паролем")]
        public async Task Login_WrongPassword_ReturnsError()
        {
            await _authService.RegisterAsync("validuser", "Qwerty123!abc");
            var (user, errorMessage) = await _authService.LoginAsync("validuser", "Wrong123!abc");
            Assert.IsNull(user, "Метод не должен возвращать пользователя");
            Assert.AreEqual("Неверный логин или пароль.", errorMessage, "Ожидается сообщение об ошибке о неверных данных");
        }

        [TestMethod]
        [DataTestMethod]
        [DataRow("", "Qwerty123!abc", "Логин и пароль не могут быть пустыми.")]
        [DataRow("validuser", "", "Логин и пароль не могут быть пустыми.")]
        [Description("M2.4 - Вход с пустыми полями")]
        public async Task Login_EmptyFields_ReturnsError(string login, string password, string expectedMessage)
        {
            var (user, errorMessage) = await _authService.LoginAsync(login, password);
            Assert.IsNull(user, "Метод не должен возвращать пользователя");
            Assert.AreEqual(expectedMessage, errorMessage, "Ожидается сообщение об ошибке о пустых полях");
        }

        [TestMethod]
        [Description("M2.5 - Вход с незарегистрированным пользователем")]
        public async Task Login_UnregisteredUser_ReturnsError()
        {
            var (user, errorMessage) = await _authService.LoginAsync("nouser", "Qwerty123!abc");
            Assert.IsNull(user, "Метод не должен возвращать пользователя");
            Assert.AreEqual("Неверный логин или пароль.", errorMessage, "Ожидается сообщение об ошибке о неверных данных");
        }
    }
}
