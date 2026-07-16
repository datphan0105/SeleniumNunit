using Final.Pages;
using Final.Utils;
using Final.Models;

namespace Final.Tests
{
    [Category("Register")]
    public class RegisterStudentTest : BaseTest
    {
        private RegisterStudentPage _registerStudentPage;
        private HomePage _homePage;
        [SetUp]
        public void SetUp()
        {
            _registerStudentPage = new RegisterStudentPage();
            _homePage = new HomePage();
        }
        public static IEnumerable<RegisterStudentData> RegisterAllFields()
        {
            return JsonDataReader.GetRegisterStudentDataByType("all");
        }
        public static IEnumerable<RegisterStudentData> RegisterMandatoryFields()
        {
            return JsonDataReader.GetRegisterStudentDataByType("mandatory");
        }

        [Test, TestCaseSource(nameof(RegisterAllFields))]
        public void RegisterStudentWithAllFields(RegisterStudentData data)
        {
            _homePage.GoToPracticeForm();
            _registerStudentPage.DoRegisterStudentAll(data);
            Assert.That(_registerStudentPage.IsAllRegisterResultMatched(data), Is.True);
        }

        [Test, TestCaseSource(nameof(RegisterMandatoryFields))]
        public void RegisterStudentWithMandatoryFields(RegisterStudentData data)
        {
            _homePage.GoToPracticeForm();
            _registerStudentPage.DoRegisterStudentMandatory(data);
            Assert.That(_registerStudentPage.IsMandatoryRegisterResultMatched(data), Is.True);
        }

    }
}