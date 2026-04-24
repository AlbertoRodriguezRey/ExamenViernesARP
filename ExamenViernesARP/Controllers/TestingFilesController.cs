using Microsoft.AspNetCore.Mvc;
using ExamenViernesARP.Models;

namespace ExamenViernesARP.Controllers;

[ApiController]
[Route("api/TestingFiles")]
public class TestingFilesController : ControllerBase
{
    private readonly IWebHostEnvironment _env;

    public TestingFilesController(IWebHostEnvironment env)
    {
        _env = env;
    }

    private string GetImagenesFolder() =>
        Path.Combine(_env.ContentRootPath, "imagenes");

    [HttpPost]
    public IActionResult UploadFile([FromBody] FileModel model)
    {
        var folder = GetImagenesFolder();
        Directory.CreateDirectory(folder);

        var bytes = Convert.FromBase64String(model.FileContent);
        var filePath = Path.Combine(folder, model.FileName);
        System.IO.File.WriteAllBytes(filePath, bytes);

        return Ok(new { message = "File saved successfully" });
    }

    [HttpGet("Images")]
    public IActionResult GetImages()
    {
        var folder = GetImagenesFolder();
        if (!Directory.Exists(folder))
            return Ok(new List<Models.FileInfo>());

        var request = HttpContext.Request;
        var host = $"{request.Scheme}://{request.Host}";

        var files = Directory.GetFiles(folder)
            .Select(f => new Models.FileInfo
            {
                fileName = Path.GetFileName(f),
                urlPath = $"{host}/imagenes/{Path.GetFileName(f)}"
            })
            .ToList();

        return Ok(files);
    }

    [HttpDelete("DeleteImagen/{fileName}")]
    public IActionResult DeleteImage(string fileName)
    {
        var filePath = Path.Combine(GetImagenesFolder(), fileName);
        if (!System.IO.File.Exists(filePath))
            return NotFound(new { message = "File not found" });

        System.IO.File.Delete(filePath);
        return Ok(new { message = "File deleted successfully" });
    }
}
