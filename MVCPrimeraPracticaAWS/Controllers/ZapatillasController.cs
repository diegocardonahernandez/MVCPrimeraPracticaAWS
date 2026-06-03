using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MVCPrimeraPracticaAWS.Models;
using MVCPrimeraPracticaAWS.Repositories;
using MVCPrimeraPracticaAWS.Services;

namespace MVCPrimeraPracticaAWS.Controllers
{
    public class ZapatillasController : Controller
    {
        private RepositoryZapatillas repository;
        private ServiceBucketS3 service;

        public ZapatillasController(RepositoryZapatillas repo, ServiceBucketS3 s3)
        {
            this.repository = repo;
            this.service = s3;
        }

        public async Task<IActionResult> Index()
        {
            List<Zapatilla> zapatillas = await this.repository.GetZapatillasAsync();
            return View(zapatillas);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Zapatilla zapatilla, IFormFile file)
        {
            if (file != null)
            {
                using (Stream stream = file.OpenReadStream())
                {
                    await this.service.UploadFileAsync(file.FileName, stream);
                }
                zapatilla.Imagen = file.FileName;
            }
            
            await this.repository.CreateZapatillaAsync(zapatilla);
            return RedirectToAction("Index");
        }
    }
}
