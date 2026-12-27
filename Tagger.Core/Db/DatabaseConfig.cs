namespace Tagger.Core.Db
{
    public class DatabaseConfig
    {
        public static string GetConnectionString()
        {
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string appFolderPath = Path.Combine(appDataPath, "Tagger.Desktop");

            Directory.CreateDirectory(appFolderPath);

            string dbFilePath = Path.Combine(appFolderPath, "tagger.db");
            return $"Data Source={dbFilePath}";
        }
    }
}
