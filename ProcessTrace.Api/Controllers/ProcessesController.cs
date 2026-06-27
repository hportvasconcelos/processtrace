using Microsoft.AspNetCore.Mvc;

namespace ProcessTrace.Api.Controllers;

[ApiController]
[Route("api/processes")]
public class ProcessesController : ControllerBase
{
    private static List<ProcessDto> processes = new();

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(processes);
    }

    [HttpPost]
    public IActionResult Create(ProcessDto process)
    {
        process.Id = Guid.NewGuid();
        process.CreatedAt = DateTime.UtcNow;

        processes.Add(process);

        return Ok(process);
    }

    [HttpPut("{id}/approve")]
    public IActionResult Approve(Guid id)
    {
        var process = processes.FirstOrDefault(p => p.Id == id);
        if (process == null) return NotFound();

        process.Status = "Approved";
        return Ok(process);
    }

    [HttpPut("{id}/reject")]
    public IActionResult Reject(Guid id)
    {
        var process = processes.FirstOrDefault(p => p.Id == id);
        if (process == null) return NotFound();

        process.Status = "Rejected";
        return Ok(process);
    }
}

public class ProcessDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string Status { get; set; } = "Pending";
    public string DataJson { get; set; } = "{}"; // 👈 diferencial da vaga
    public DateTime CreatedAt { get; set; }
}
