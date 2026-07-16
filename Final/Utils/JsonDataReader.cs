using Newtonsoft.Json;
using Final.Models;

namespace Final.Utils
{
    public static class JsonDataReader
    {
        public static List<RegisterStudentData> GetRegisterStudentData()
        {
            string filePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "TestData",
                "RegisterStudentData.json");

            string json = File.ReadAllText(filePath);

            return JsonConvert.DeserializeObject<List<RegisterStudentData>>(json);
        }
        public static IEnumerable<RegisterStudentData> GetRegisterStudentDataByType(string type)
        {
            return GetRegisterStudentData().Where(data => data.Type == type);
        }
        public static List<SearchBooksData> GetSearchBooksData()
        {
            string filePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "TestData",
                "SearchBooksData.json");

            string json = File.ReadAllText(filePath);

            return JsonConvert.DeserializeObject<List<SearchBooksData>>(json);
        }
        public static IEnumerable<SearchBooksData> GetSearchBooksDataByType(string type)
        {
            return GetSearchBooksData().Where(data => data.Type == type);
        }
        public static List<LoginData> GetLoginData()
        {
            string filePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "TestData",
                "LoginData.json");

            string json = File.ReadAllText(filePath);

            return JsonConvert.DeserializeObject<List<LoginData>>(json);
        }
    }
}