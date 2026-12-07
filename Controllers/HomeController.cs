using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using SignPDFDocumentswithDigitalCertificates.Services;

namespace SignPDFDocumentswithDigitalCertificates.Controllers;

public class HomeController : Controller
{
    private const long MaxFileSize = 20 * 1024 * 1024;
    private readonly IPdfSigningService _signer;
    private readonly IWebHostEnvironment _env;
    private readonly IMemoryCache _cache;

    public HomeController(IPdfSigningService signer, IWebHostEnvironment env, IMemoryCache cache)
    {
        _signer = signer;
        _env = env;
        _cache = cache;
    }

    public IActionResult Index() => View();

    /// <summary>Signs the PDF. Falls back to the bundled samples when no file is uploaded.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(50 * 1024 * 1024)]
    public async Task<IActionResult> Sign(IFormFile? pdfFile, IFormFile? certFile, string? password)
    {
        if (string.IsNullOrEmpty(password))
            return BadRequest(new { message = "Certificate password is required." });

        try
        {
            if (pdfFile != null && !HasExtension(pdfFile, ".pdf"))
                return BadRequest(new { message = "Only .pdf documents are allowed." });
            if (certFile != null && !(HasExtension(certFile, ".pfx") || HasExtension(certFile, ".p12")))
                return BadRequest(new { message = "Only .pfx or .p12 certificates are allowed." });
            if ((pdfFile?.Length ?? 0) > MaxFileSize || (certFile?.Length ?? 0) > MaxFileSize)
                return BadRequest(new { message = "File is too large (20 MB max)." });

            byte[] pdf = pdfFile != null
                ? await ReadAsync(pdfFile)
                : await System.IO.File.ReadAllBytesAsync(Path.Combine(_env.WebRootPath, "Samples", "SampleDocument.pdf"));
            byte[] cert = certFile != null
                ? await ReadAsync(certFile)
                : await System.IO.File.ReadAllBytesAsync(Path.Combine(_env.WebRootPath, "Samples", "TestCertificate.pfx"));

            byte[] signed = await _signer.SignAsync(pdf, cert, password);

            var id = Guid.NewGuid().ToString("N");
            _cache.Set(id, signed, TimeSpan.FromMinutes(10));
            return Ok(new { message = "PDF signed successfully.", downloadUrl = Url.Action(nameof(Download), new { id }) });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception)
        {
            return BadRequest(new { message = "Signing failed. Verify the PDF, certificate and password." });
        }
    }

    [HttpGet]
    public IActionResult Download(string id)
    {
        if (_cache.TryGetValue(id, out byte[]? data) && data != null)
            return File(data, "application/pdf", "SignedDocument.pdf");
        return NotFound("The signed document has expired. Please sign again.");
    }

    public IActionResult Error() => Content("An unexpected error occurred.");

    private static bool HasExtension(IFormFile f, string ext) =>
        string.Equals(Path.GetExtension(f.FileName), ext, StringComparison.OrdinalIgnoreCase);

    private static async Task<byte[]> ReadAsync(IFormFile f)
    {
        using var ms = new MemoryStream();
        await f.CopyToAsync(ms);
        return ms.ToArray();
    }
}
