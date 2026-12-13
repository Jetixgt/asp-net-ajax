using System.Security.Claims;
using aspnetWebApp.Data;
using aspnetWebApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace aspnetWebApp.Pages;

// страница "Мои резюме" доступна только вошедшим пользователям
[Authorize]
public class MyResumesModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public MyResumesModel(ApplicationDbContext db)
    {
        _db = db;
    }

    public List<Student> Resumes { get; private set; } = new();

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task OnGetAsync()
    {
        Resumes = await _db.Students
            .Where(student => student.UserId == CurrentUserId)
            .OrderByDescending(student => student.Id)
            .ToListAsync();
    }

    // удаление резюме через AJAX: удалить можно только своё резюме
    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var resume = await _db.Students
            .FirstOrDefaultAsync(student => student.Id == id && student.UserId == CurrentUserId);

        if (resume is null)
        {
            return NotFound(new { success = false, message = "Резюме не найдено" });
        }

        _db.Students.Remove(resume);
        await _db.SaveChangesAsync();

        var left = await _db.Students.CountAsync(student => student.UserId == CurrentUserId);
        return new JsonResult(new { success = true, left });
    }
}
