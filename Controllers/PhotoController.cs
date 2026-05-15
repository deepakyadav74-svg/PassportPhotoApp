using Microsoft.AspNetCore.Mvc;
using PassportPhotoApp.Models;
using PassportPhotoApp.Services;

namespace PassportPhotoApp.Controllers
{
    public class PhotoController : Controller
    {
        private readonly RemoveBgService _removeBgService;
        private readonly PassportPhotoService _passportService;

        public PhotoController(RemoveBgService removeBgService, PassportPhotoService passportPhotoService)
        {
            _removeBgService = removeBgService;
            _passportService = passportPhotoService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Upload(UploadPhotoModel model)
        {
            if (model.Photo == null)
            {
                return Json(new
                {
                    success = false,
                    message = "No file uploaded"
                });
            }

            string result =
                await _removeBgService.RemoveBackground(model.Photo);

            return Json(new
            {
                success = true,
                imageUrl = result
            });
        }

        [HttpPost]
        public IActionResult ApplyBackground(string imagePath, string bgColor)
        {
            try
            {
                string finalImage = _passportService.ApplyBackground(imagePath, bgColor);

                return Json(new
                {
                    success = true,
                    finalImage = finalImage
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}