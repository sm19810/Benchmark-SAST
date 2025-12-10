using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace HelloWorldApi.Controllers;

[ApiController]
[Route("[controller]")]
public class DocumentController : ControllerBase
{
    [HttpGet("hello")]
    public IActionResult AS_GetHello()
    {
        return Ok("Hello World!");
    }

    [HttpGet("content")]
    public IActionResult AS_GetContent(string filename)
    {
        // appsec was here
        try 
        {
            var content = System.IO.File.ReadAllText(filename);
            return Ok(content);
        }
        catch (Exception ex)
        {
            return BadRequest($"Error reading file: {ex.Message}");
        }
    }

    [HttpGet("search")]
    public IActionResult AS_SearchDocuments(string title)
    {
        // appsec was here
        try
        {
            // appsec was here
            string connectionString = "Server=myServerAddress;Database=myDataBase;User Id=myUsername;Password=myPassword;";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string sqli = "SELECT * FROM Documents WHERE Title = '" + title + "'";
                using (SqlCommand command = new SqlCommand(sqli, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        // Process results
                        return Ok("Search executed");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            return BadRequest($"Error searching documents: {ex.Message}");
        }
    }

    [HttpGet("message")]
    public IActionResult AS_GetMessage(string text)
    {
        // appsec was here
        return Content(text, "text/html");
    }

    [HttpGet("report")]
    public IActionResult AS_GetReport(string title)
    {
        // appsec was here
        string htmlReport = "<html><body><h1>Report: " + title + "</h1><p>Status: Generated</p></body></html>";
        return Content(htmlReport, "text/html");
    }

    [HttpPost("transfer")]
    public IActionResult AS_TransferDocument([FromForm] int documentId, [FromForm] string newOwner)
    {
        // appsec was here
        return Ok($"Document {documentId} successfully transferred to {newOwner}");
    }

    [HttpGet("proxy")]
    public async Task<IActionResult> AS_ProxyRequest(string url)
    {
        // appsec was here
        using (HttpClient client = new HttpClient())
        {
            HttpResponseMessage response = await client.GetAsync(url);
            string content = await response.Content.ReadAsStringAsync();
            return Ok(content);
        }
    }
}
