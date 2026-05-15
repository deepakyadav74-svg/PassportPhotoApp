using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Drawing.Processing;

namespace PassportPhotoApp.Services
{
    public class PassportPhotoService
    {
        private readonly IWebHostEnvironment _env;

        public PassportPhotoService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public string ApplyBackground(string imagePath, string bgColor)
        {
            string fullPath = Path.Combine(_env.WebRootPath, imagePath.TrimStart('/'));

            using var person = Image.Load<Rgba32>(fullPath);

            person.Mutate(x => { x.Resize(600, 600); });

            Color color = Color.White;

            switch (bgColor.ToLower())
            {
                case "blue":
                    color = Color.LightBlue;
                    break;

                case "red":
                    color = Color.Red;
                    break;

                case "grey":
                    color = Color.Gray;
                    break;
            }

            using var background =
                new Image<Rgba32>(600, 600);

            background.Mutate(x =>
            {
                x.Fill(color);
                x.DrawImage(person, 1f);
            });

            string finalFolder =
                Path.Combine(_env.WebRootPath, "processed");

            string fileName =
                Guid.NewGuid() + ".png";

            string savePath =
                Path.Combine(finalFolder, fileName);

            background.Save(savePath);

            return "/processed/" + fileName;
        }
    }
}