using Microsoft.AspNetCore.Mvc;
using MvcCoreAWSS3.Services;

namespace MvcCoreAWSS3.Controllers
{
    public class AwsFilesController : Controller
    {
        private ServiceStorageS3 service;

        public AwsFilesController(ServiceStorageS3 service )
        {
            this.service = service;
        }

        public async Task<IActionResult> Index()
        {
            List<string> files = await this.service.GetFilesAsync();
            ViewData["MENSAJE"] = TempData["MENSAJE"];
            return View(files);
        }

        public IActionResult UploadFile()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            int codigo = 0;
            using(Stream stream = file.OpenReadStream() )
            {
                codigo = await this.service.UploadFileAsync(file.FileName, stream);
            }
            TempData["MENSAJE"] = "HTTP STATUS CODE: " + codigo;
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteFile(string fileName)
        {
            await this.service.DeleteFileAsync(fileName);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> PrivateFile(string fileName )
        {
            Stream stream = await this.service.GetPrivateFileAsync(fileName);
            return File(stream, "image/png");
        }
    }
}
