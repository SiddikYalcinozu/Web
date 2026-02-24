using Microsoft.AspNetCore.Mvc;
using Web.Models;

namespace Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View(Veritabani.Resim);
        }

        public IActionResult Ekle()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Ekle(HomeModel model, IFormFile file)
        {
            if (file != null)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                model.Id = Veritabani.Resim.Count + 1;
                model.ResimUrl = "/images/" + fileName;

                Veritabani.Resim.Add(model);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Guncelle(int id, IFormFile file)
        {
            var resim = Veritabani.Resim.FirstOrDefault(x => x.Id == id);

            if (resim == null || file == null || file.Length == 0)
                return RedirectToAction("Index");

            // Eski dosyayı sil
            var eskiDosyaAdi = Path.GetFileName(resim.ResimUrl);
            var eskiYol = Path.Combine(Directory.GetCurrentDirectory(),
                                        "wwwroot/images",
                                        eskiDosyaAdi);

            if (System.IO.File.Exists(eskiYol))
                System.IO.File.Delete(eskiYol);

            // Yeni dosyayı kaydet
            var yeniDosyaAdi = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var yeniYol = Path.Combine(Directory.GetCurrentDirectory(),
                                       "wwwroot/images",
                                       yeniDosyaAdi);

            using (var stream = new FileStream(yeniYol, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Url güncelle
            resim.ResimUrl = "/images/" + yeniDosyaAdi;

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Sil(int id)
        {
            var resim = Veritabani.Resim.FirstOrDefault(x => x.Id == id);

            if (resim != null)
            {
                var yol = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", resim.ResimUrl.Split('/').Last());

                if (System.IO.File.Exists(yol))
                {
                    System.IO.File.Delete(yol);
                }

                Veritabani.Resim.Remove(resim);
            }

            return RedirectToAction("Index");
        }
    }
}