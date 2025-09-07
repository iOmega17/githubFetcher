using Microsoft.AspNetCore.Mvc;
using LibGit2Sharp;
using System.IO;
using backend.Models;
using PdfSharp.Pdf;
using PdfSharp.Drawing;
using System.Text;


[ApiController]
[Route("api/[controller]")]
public class Repo2PdfController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Repo2Pdf request)
    {
        // Cloning the repository
        var tempPath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempPath);
        try
        {
            Repository.Clone(request.RepoUrl, tempPath);
            using (var repo = new Repository(tempPath))
            {
                // No need to do anything, just dispose
            }
            var document = new PdfDocument();
            document.Info.Title = "Converted Repository";
            var gfx = XGraphics.FromPdfPage(document.AddPage());
            // Initialize font before using it in gfx.DrawString
            var myFont = new XFont("Arial", 10, XFontStyleEx.Regular);
            var files = Directory.GetFiles(tempPath, "*.*", SearchOption.AllDirectories);
            var sb = new StringBuilder();
            foreach (var file in files)
            {
                sb.AppendLine($"File: {Path.GetRelativePath(tempPath, file)}");
            }
            gfx.DrawString(sb.ToString(), myFont, XBrushes.Black,
                new XRect(0, 0, document.Pages[0].Width, document.Pages[0].Height),
                XStringFormats.TopLeft);
            using var stream = new MemoryStream();
            document.Save(stream, false);
            stream.Position = 0;
            return File(stream.ToArray(), "application/pdf", request.OutputFileName ?? "output.pdf");
            // Here you would add the logic to convert the repository contents to a PDF
            // and return it as a file response.
        }
        catch (Exception ex)
        {
            return BadRequest($"Error processing request: {ex.Message}");
        }

        finally
        {
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    Directory.Delete(tempPath, true);
                    break;
                }
                catch (IOException)
                {
                    await Task.Delay(500); // Wait half a second and retry
                }
                catch (UnauthorizedAccessException)
                {
                    await Task.Delay(500);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting temp directory: {ex.Message}");
                    break;
                }
            }
        }

    }
}