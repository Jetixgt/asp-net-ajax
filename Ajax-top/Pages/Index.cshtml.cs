using aspnetWebApp.Data;
using aspnetWebApp.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace aspnetWebApp.Pages;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public IndexModel(ApplicationDbContext db)
    {
        _db = db;
    }

    // сколько резюме сейчас висит на доске
    public int ResumeCount { get; private set; }

    // три самых свежих резюме для главной страницы
    public List<Student> Latest { get; private set; } = new();

    public async Task OnGetAsync()
    {
        ResumeCount = await _db.Students.CountAsync();
        Latest = await _db.Students
            .OrderByDescending(student => student.Id)
            .Take(3)
            .ToListAsync();
    }
}
