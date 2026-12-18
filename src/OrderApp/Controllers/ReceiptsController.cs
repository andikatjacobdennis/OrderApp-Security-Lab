using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace OrderApp.Controllers;

// Receipts are text files in the "receipts" folder, for example receipts/1001.txt.
[ApiController]
[Route("receipts")]
public class ReceiptsController : ControllerBase
{
    private static readonly string Folder = Path.Combine(AppContext.BaseDirectory, "receipts");

    // GET /receipts?name=1001.txt returns that receipt.
    [HttpGet]
    public IActionResult Get([FromQuery] string name)
    {
        string? path = ReceiptPath(name);
        if (path is null || !System.IO.File.Exists(path))
        {
            return NotFound();
        }
        return Content(System.IO.File.ReadAllText(path), "text/plain");
    }

    // GET /receipts/json?name=1001.txt returns the receipt as JSON.
    [HttpGet("json")]
    public IActionResult GetJson([FromQuery] string name)
    {
        string? path = ReceiptPath(name);
        if (path is null || !System.IO.File.Exists(path))
        {
            return NotFound();
        }
        var receipt = new { Name = name, Lines = System.IO.File.ReadAllLines(path) };
        return Content(JsonConvert.SerializeObject(receipt), "application/json");
    }

    // Only a plain file name is allowed, and the full path must stay inside the receipts folder.
    // "1001.txt" is fine. "../appsettings.json" and "C:\Windows\win.ini" return null.
    private static string? ReceiptPath(string name)
    {
        string fileName = Path.GetFileName(name);
        if (string.IsNullOrWhiteSpace(fileName) || fileName != name)
        {
            return null;
        }
        string fullPath = Path.GetFullPath(Path.Combine(Folder, fileName));
        return fullPath.StartsWith(Folder + Path.DirectorySeparatorChar, StringComparison.Ordinal) ? fullPath : null;
    }
}
