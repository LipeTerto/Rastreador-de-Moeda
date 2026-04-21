using CurrencyApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CurrencyController : ControllerBase
{
    private readonly CurrencyService _service;

    public CurrencyController(CurrencyService service)
    {
        _service = service;
    }

    // GET api/currency/latest
    [HttpGet("latest")]
    public async Task<IActionResult> GetLatest()
    {
        var quotes = await _service.GetLatestAsync();
        return Ok(quotes);
    }

    // GET api/currency/history/USD
    [HttpGet("history/{code}")]
    public async Task<IActionResult> GetHistory(string code)
    {
        var quotes = await _service.GetHistoryAsync(code);
        if (!quotes.Any()) return NotFound($"No records found for {code}");
        return Ok(quotes);
    }
}