using OpenQA.Selenium;
using Final.Core;
using OpenQA.Selenium.Support.UI;
using Final.Models;
using Final.Report;

namespace Final.Pages
{
    public class RegisterStudentPage
    {
        //Locator
        private WebObject _txtFirstName = new WebObject(By.Id("firstName"), "Enter UserFirstName");
        private WebObject _txtLastName = new WebObject(By.Id("lastName"), "Enter UserLastName ");
        private WebObject _txtEmail = new WebObject(By.Id("userEmail"), "Enter UserEmail");
        private WebObject _rdoGender = new WebObject(By.XPath("//div[@id='genterWrapper']//label[preceding-sibling::input[@value='Male']]"), "Select UserGender");
        private WebObject _txtMobile = new WebObject(By.Id("userNumber"), "Enter UserPhoneNumber");
        private WebObject _dtpDateOfBirth = new WebObject(By.Id("dateOfBirthInput"), "DatePicker");
        private WebObject _sltMonth = new WebObject(By.XPath("//select[@class='react-datepicker__month-select']"), "Select Month");
        private WebObject _sltYear = new WebObject(By.XPath("//select[@class='react-datepicker__year-select']"), "Select Year");
        private WebObject _cboSubjects = new WebObject(By.Id("subjectsInput"), "Select Subjects");
        private WebObject _chkHobbies = new WebObject(By.XPath("//label[preceding-sibling::input[@id='hobbies-checkbox-3']]"), "Select Hobbies");
        private WebObject _imgPicture = new WebObject(By.Id("uploadPicture"), "Upload Picture");
        private WebObject _txaCurrentAddress = new WebObject(By.Id("currentAddress"), "Enter Current Address");
        private WebObject _ddlState = new WebObject(By.Id("react-select-3-input"), "Select State");
        private WebObject _ddlCity = new WebObject(By.Id("react-select-4-input"), "Select City");
        private WebObject _btnSubmit = new WebObject(By.Id("submit"), "Click Submit");

        //action    
        public void EnterFirstName(string firstname)
        {
            _txtFirstName.EnterText(firstname);
        }
        public void EnterLastName(string lastname)
        {
            _txtLastName.EnterText(lastname);
        }
        public void EnterUserEmail(string email)
        {
            _txtEmail.EnterText(email);
        }
        public void SelectGender()
        {
            _rdoGender.CLickOnElement();
        }
        public void EnterUserMobile(string mobile)
        {
            _txtMobile.EnterText(mobile);
        }
        public void SelectDateOfBirth(string day, string month, string year)
        {
            _dtpDateOfBirth.CLickOnElement();
            var yearDropdown = _sltYear.WaitForElementToBeVisible();
            new SelectElement(yearDropdown).SelectByText(year);
            var monthDropdown = _sltMonth.WaitForElementToBeVisible();
            new SelectElement(monthDropdown).SelectByText(month);
            GetDay(day).CLickOnElement();
        }
        private WebObject GetDay(string day)
        {
            string formattedDay = day.PadLeft(2, '0');
            return new WebObject(By.XPath(
            $"//div[contains(@class,'react-datepicker__day--0{formattedDay}') " +
            $"and not(contains(@class,'react-datepicker__day--outside-month'))]"), $"Select Day {day}");
        }
        public void EnterSubjects(string subjects)
        {
            _cboSubjects.EnterText(subjects);
            var input = _cboSubjects.WaitForElementToBeVisible();
            input.SendKeys(Keys.Enter);
        }
        public void SelectHobbies()
        {
            _chkHobbies.CLickOnElement();
        }
        public void SelectPicture(string picture)
        {
            var input = _imgPicture.WaitForElementToBeVisible();
            input.SendKeys(picture);
        }
        public void EnterCurrentAddress(string address)
        {
            _txaCurrentAddress.EnterText(address);
        }
        public void EnterState(string state)
        {
            _ddlState.EnterText(state);
            var input = _ddlState.WaitForElementToBeVisible();
            input.SendKeys(Keys.Enter);
        }
        public void EnterCity(string city)
        {
            _ddlCity.EnterText(city);
            var input = _ddlCity.WaitForElementToBeVisible();
            input.SendKeys(Keys.Enter);
        }
        public void ClickSubmit()
        {
            _btnSubmit.CLickOnElement();
        }
        public void DoRegisterStudentAll(RegisterStudentData data)
        {
            ExtentReportHelper.LogInfo("Start register student with all fields");
            EnterFirstName(data.FirstName);
            EnterLastName(data.LastName);
            EnterUserEmail(data.Email);
            SelectGender();
            EnterUserMobile(data.Mobile);
            SelectDateOfBirth(data.Day, data.Month, data.Year);
            EnterSubjects(data.Subjects);
            SelectHobbies();
            SelectPicture(data.Picture);
            EnterCurrentAddress(data.CurrentAddress);
            EnterState(data.State);
            EnterCity(data.City);
            ClickSubmit();
        }
        public void DoRegisterStudentMandatory(RegisterStudentData data)
        {
            ExtentReportHelper.LogInfo("Start register student with mandatory fields");
            EnterFirstName(data.FirstName);
            EnterLastName(data.LastName);
            SelectGender();
            EnterUserMobile(data.Mobile);
            SelectDateOfBirth(data.Day, data.Month, data.Year);
            ClickSubmit();
        }
        private WebObject GetPopupValueByLabel(string label)
        {
            return new WebObject(By.XPath($"//td[text()='{label}']/following-sibling::td"), $"Popup value of {label}");
        }
        private bool VerifyPopupValue(string label, string expected)
        {
            string actual = GetPopupValueByLabel(label).GetText();
            if (actual == expected)
            {
                ExtentReportHelper.LogPass($"{label} matched. Expected: {expected}, Actual: {actual}");
                return true;
            }
            ExtentReportHelper.LogFail($"{label} NOT matched. Expected: {expected}, Actual: {actual}");
            return false;
        }
        public bool IsAllRegisterResultMatched(RegisterStudentData data)
        {
            bool result = true;
            string expectedFullName = $"{data.FirstName} {data.LastName}";
            result = result & VerifyPopupValue("Student Name", expectedFullName);
            result = result & VerifyPopupValue("Student Email", data.Email);
            result = result & VerifyPopupValue("Mobile", data.Mobile);
            result = result & VerifyPopupValue("Date of Birth", $"{data.Day} {data.Month},{data.Year}");
            result = result & VerifyPopupValue("Subjects", data.Subjects);
            result = result & VerifyPopupValue("Address", data.CurrentAddress);
            result = result & VerifyPopupValue("State and City", $"{data.State} {data.City}");
            return result;
        }
        public bool IsMandatoryRegisterResultMatched(RegisterStudentData data)
        {
            bool result = true;
            string expectedFullName = $"{data.FirstName} {data.LastName}";
            result = result & VerifyPopupValue("Student Name", expectedFullName);
            result = result & VerifyPopupValue("Mobile", data.Mobile);
            result = result & VerifyPopupValue("Date of Birth", $"{data.Day} {data.Month},{data.Year}");
            return result;
        }
    }
}