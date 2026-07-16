using Final.Pages;
using Final.Utils;
using Final.Models;

namespace Final.Tests
{
    [Category("Profile")]
    public class ProfileTest : BaseTest
    {
        private HomePage _homePage;
        private LoginPage _loginPage;
        private ProfilePage _profilePage;
        private BookStorePage _bookStorePage;
        private BookDetailPage _bookDetailPage;

        [SetUp]
        public void Setup()
        {
            _homePage = new HomePage();
            _loginPage = new LoginPage();
            _profilePage = new ProfilePage();
            _bookStorePage = new BookStorePage();
            _bookDetailPage = new BookDetailPage();
            var loginData = JsonDataReader.GetLoginData()[0];
            _homePage.GoToLogin();
            _loginPage.DoLogin(loginData.Username, loginData.Password);
        }
        public static IEnumerable<SearchBooksData> SearchBooksToDelete()
        {
            return JsonDataReader.GetSearchBooksDataByType("delete");
        }

        [Test, TestCaseSource(nameof(SearchBooksToDelete))]
        public void DeleteBook(SearchBooksData data)
        {
            bool isBookExisted = _profilePage.DeleteBookIfExists(data.BookName);
            if (isBookExisted)
            {
                _profilePage.DoSearch(data.BookName);
                Assert.That(_profilePage.IsDeletedBookNotDisplayed(data.BookName), Is.True);
            }
            else
            {
            _profilePage.ClickGoToBookStore();
            _bookStorePage.GoToBookDetail(data.BookName);
            _bookDetailPage.AddBookToCollection();
            _homePage.ClickProfile();
            _profilePage.DoDelete(data.BookName);
            _profilePage.DoSearch(data.BookName);
            Assert.That(_profilePage.IsDeletedBookNotDisplayed(data.BookName), Is.True);
            }
        }
    }
}