using Final.Pages;
using Final.Utils;
using Final.Models;

namespace Final.Tests
{
    [Category("Search")]
    public class SearchBookStoreTest : BaseTest
    {
        private BookStorePage _searchBook;
        private HomePage _homePage;
        [SetUp]
        public void Setup()
        {
            _searchBook = new BookStorePage();
            _homePage = new HomePage();
        }
        public static IEnumerable<SearchBooksData> SearchWithSpecialChar()
        {
            return JsonDataReader.GetSearchBooksDataByType("special");
        }
        public static IEnumerable<SearchBooksData> SearchWithNormalChar()
        {
            return JsonDataReader.GetSearchBooksDataByType("normal");
        }

        [Test, TestCaseSource(nameof(SearchWithSpecialChar))]
        public void SearchBookWithSpecialChar(SearchBooksData data)
        {
            _homePage.GoToBookStore();
            _searchBook.DoSearch(data.BookName);
            Assert.That(_searchBook.AreSearchBooksResultsMatched(data.BookName));
        }
        [Test, TestCaseSource(nameof(SearchWithNormalChar))]
        public void SearchBookWithNormalChar(SearchBooksData data)
        {
            _homePage.GoToBookStore();
            _searchBook.DoSearch(data.BookName);
            Assert.That(_searchBook.AreSearchBooksResultsMatched(data.BookName));
        }
    }
}