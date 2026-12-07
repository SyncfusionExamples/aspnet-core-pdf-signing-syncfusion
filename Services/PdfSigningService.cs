using Syncfusion.Drawing;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Pdf.Parsing;
using Syncfusion.Pdf.Security;

namespace SignPDFDocumentswithDigitalCertificates.Services;

/// <summary>Signs PDF documents with an A1 certificate (.pfx / .p12).</summary>
public interface IPdfSigningService
{
    Task<byte[]> SignAsync(byte[] pdfBytes, byte[] certificateBytes, string password);
}

/// <summary>Syncfusion PDF based implementation of <see cref="IPdfSigningService"/>.</summary>
public class PdfSigningService : IPdfSigningService
{
    private const string Reason = "Document Approval";

    public Task<byte[]> SignAsync(byte[] pdfBytes, byte[] certificateBytes, string password)
    {
        // Syncfusion APIs are synchronous; run on a worker thread to keep the request thread free.
        return Task.Run(() => Sign(pdfBytes, certificateBytes, password));
    }

    private static byte[] Sign(byte[] pdfBytes, byte[] certificateBytes, string password)
    {
        string signerName = GetSignerName(certificateBytes, password);

        using var pdfStream = new MemoryStream(pdfBytes);
        using var certStream = new MemoryStream(certificateBytes);
        using var document = new PdfLoadedDocument(pdfStream);

        var certificate = new PdfCertificate(certStream, password);
        var page = document.Pages[0];

        // Visible signature on the first page.
        var signature = new PdfSignature(document, page, certificate, "DigitalSignature")
        {
            Bounds = new RectangleF(350, 700, 200, 60),
            Reason = Reason,
            ContactInfo = signerName
        };

        // Draw signer, date/time and reason inside the signature box.
        PdfGraphics g = signature.Appearance.Normal.Graphics;
        var font = new PdfStandardFont(PdfFontFamily.Helvetica, 8);
        string text = $"Digitally signed by: {signerName}\nDate: {DateTime.Now:yyyy.MM.dd HH:mm:ss zzz}\nReason: {Reason}";
        g.DrawRectangle(PdfPens.Gray, new RectangleF(0, 0, 200, 60));
        g.DrawString(text, font, PdfBrushes.Black, new PointF(4, 4));

        using var output = new MemoryStream();
        document.Save(output);
        document.Close(true);
        return output.ToArray();
    }

    /// <summary>Reads the common name from the certificate; also validates the password.</summary>
    private static string GetSignerName(byte[] certificateBytes, string password)
    {
        try
        {
            using var cert = new X509Certificate2(certificateBytes, password);
            return cert.GetNameInfo(X509NameType.SimpleName, false) ?? "Unknown";
        }
        catch (CryptographicException)
        {
            throw new InvalidOperationException("Incorrect certificate password, or the file is not a valid .pfx/.p12 certificate.");
        }
    }
}

