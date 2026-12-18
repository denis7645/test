using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Fitness_Gym.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SystemController : ControllerBase
{
    private readonly IHostApplicationLifetime _appLifetime;

    // Внедряем сервис управления жизненным циклом приложения
    public SystemController(IHostApplicationLifetime appLifetime)
    {
        _appLifetime = appLifetime;
    }

    [HttpGet("stats")]
    public IActionResult GetStats()
    {
        var process = Process.GetCurrentProcess();

        // Память в Мегабайтах
        var memory = process.WorkingSet64 / (1024 * 1024);

        // Время работы
        var uptime = DateTime.Now - process.StartTime;

        return Ok(new
        {
            Uptime = $"{uptime.Hours} ч {uptime.Minutes} мин {uptime.Seconds} сек",
            Memory = $"{memory} МБ",
            Threads = process.Threads.Count,
            ProcessorCount = Environment.ProcessorCount,
            OS = Environment.OSVersion.ToString(),
            DotNetVersion = Environment.Version.ToString()
        });
    }

    [HttpPost("restart")]
    public IActionResult RestartServer()
    {
        // Запускаем остановку в отдельном потоке, чтобы успеть вернуть ответ браузеру
        _ = Task.Run(async () =>
        {
            await Task.Delay(500); // Ждем полсекунды
            _appLifetime.StopApplication(); // Останавливаем сервер
        });

        return Ok("Сервер останавливается...");
    }
}
