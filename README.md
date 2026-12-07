# Sign PDF Documents with Digital Certificates Using Syncfusion .NET PDF Library

An ASP.NET Core MVC (.NET 8) sample that uses the Syncfusion [.NET PDF Library](https://www.syncfusion.com/document-sdk/net-pdf-library/) to sign a PDF with an A1 digital certificate (`.pfx` or `.p12`). It includes a web UI.

## Pages

- Home (`/`): upload a PDF and a certificate, enter the certificate password, and download the signed PDF.

The page lets you upload your own files or use the built-in sample files. Click **Generate Signed PDF** to sign the document. The signed PDF downloads automatically, and a success or error message appears on the page.

## Signing options

The signature is a visible signature field on the first page of the PDF.

| Setting | Value |
|---|---|
| Position (X, Y) | 350, 700 |
| Size (width, height) | 200 x 60 |
| Signer name | Read from the certificate |
| Date and time | The time of signing |
| Reason | Document Approval |

Notes:

- The password box is always visible, because a sample certificate is always selected.
- **Generate Signed PDF** stays disabled until you type a password.
- The sample certificate password is `syncfusion`. The password box is prefilled with it, so the button is enabled on load. Change it when you upload your own certificate.
- If you upload no file, the server uses the matching sample file.

## Features

- PDF signing: `PdfSignature` with a certificate loaded through `PdfCertificate`.
- Visible appearance: the signer, date and reason are drawn with `PdfGraphics` on the signature appearance.
- Validation: the app accepts only `.pdf` documents and `.pfx` or `.p12` certificates, up to 20 MB each.
- Async processing: signing runs off the request thread, so the page stays responsive.
- Download: signed PDFs are kept in memory for 10 minutes and are never written to disk.

## Project structure

| Path | Purpose |
|---|---|
| `Program.cs` | License and service registration. |
| `Controllers/HomeController.cs` | Serves the page, validates input, runs signing and returns the signed file. |
| `Services/PdfSigningService.cs` | Signs the PDF with Syncfusion PDF. |
| `Views/` | Razor layout and the home page (Bootstrap 5). |
| `wwwroot/` | `css/site.css` and the sample files in `Samples/`. |

## Running the sample

1. Install the .NET 8 SDK.
2. Open a terminal in the project folder.
3. Restore and run:

   ```bash
   dotnet restore
   dotnet run --urls http://localhost:5100
   ```

4. Open <http://localhost:5100> in a browser.

## Syncfusion license

A license key is required. Without one, the signed PDF carries a trial notice. Add your license key in `Program.cs`, before the services are registered:

```csharp
Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("");
```

A free community license is available at https://www.syncfusion.com/products/communitylicense.

## Sample files

- `wwwroot/Samples/SampleDocument.pdf` is the default PDF.
- `wwwroot/Samples/TestCertificate.pfx` is the default certificate. Its password is `syncfusion`.
- Replace either file to change the defaults.
