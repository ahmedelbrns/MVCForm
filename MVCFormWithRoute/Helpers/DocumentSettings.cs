namespace Demo.PL.Helpers
{
    public static class DocumentSettings
    {
        public static string UploadFile(IFormFile file, string folderName)
        {
            if (file == null || file.Length == 0)
                return null;

            // 1. Get folder path
            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", folderName);
            //string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Files",folderName );

            // 2. Create folder if not exists
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // 3. Generate unique filename
            string fileName = $"{Guid.NewGuid()}_{file.FileName}";

            // 4. Get file path
            string filePath = Path.Combine(folderPath, fileName);

            // 5. Save file
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(fileStream);
            }

            return fileName;
        }

        public static void DeleteFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName))
                return;

            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", folderName, fileName);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }

    }
}
