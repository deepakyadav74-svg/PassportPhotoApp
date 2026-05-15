using System.Net.Http.Headers;

namespace PassportPhotoApp.Services
{
    public class RemoveBgService
    {
        private readonly IWebHostEnvironment _env;

        public RemoveBgService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> RemoveBackground(IFormFile file)
        {
            string apiKey = "Uxc4wa23NZgNyo1FpgekEq8v";

            string uploadPath = Path.Combine(_env.WebRootPath, "uploads");

            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);

            string filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            using var client = new HttpClient();

            client.DefaultRequestHeaders.Add("X-Api-Key", apiKey);

            using var formData = new MultipartFormDataContent();

            var imageContent = new ByteArrayContent(await File.ReadAllBytesAsync(filePath));

            imageContent.Headers.ContentType =
                MediaTypeHeaderValue.Parse("application/octet-stream");

            formData.Add(imageContent, "image_file", fileName);

            formData.Add(new StringContent("auto"), "size");

            var response = await client.PostAsync(
                "https://api.remove.bg/v1.0/removebg",
                formData);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Background removal failed");
            }

            byte[] resultBytes = await response.Content.ReadAsByteArrayAsync();

            string processedFolder =
                Path.Combine(_env.WebRootPath, "processed");

            if (!Directory.Exists(processedFolder))
            {
                Directory.CreateDirectory(processedFolder);
            }

            string outputFile = Guid.NewGuid() + ".png";

            string outputPath = Path.Combine(processedFolder, outputFile);

            await File.WriteAllBytesAsync(outputPath, resultBytes);

            return "/processed/" + outputFile;
        }
    }
}

