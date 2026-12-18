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
    // Planted for the security video: the name comes straight from the address.
    [HttpGet]
    public IActionResult Get([FromQuery] string name)
    {
        string path = Path.Combine(Folder, name);
        if (!System.IO.File.Exists(path))
        {
            return NotFound();
        }
        return Content(System.IO.File.ReadAllText(path), "text/plain");
    }

    // GET /receipts/json?name=1001.txt returns the receipt as JSON.
    [HttpGet("json")]
    public IActionResult GetJson([FromQuery] string name)
    {
        string path = Path.Combine(Folder, name);
        if (!System.IO.File.Exists(path))
        {
            return NotFound();
        }
        var receipt = new { Name = name, Lines = System.IO.File.ReadAllLines(path) };
        return Content(JsonConvert.SerializeObject(receipt), "application/json");
    }
}
