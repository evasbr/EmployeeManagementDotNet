using Microsoft.AspNetCore.Mvc;

public class ErrorController : Controller
{
    [Route("Error/{statusCode}")]
    public IActionResult HttpStatusCodeHandler(int statusCode)
    {
        switch (statusCode)
        {
            case 404:
                ViewBag.ErrorMessage = "Maaf, halaman yang Anda cari tidak ditemukan.";
                return View("NotFound");

            default:
                ViewBag.ErrorMessage = "Terjadi kesalahan pada server.";
                return View("GenericError");
        }
    }
}