using System.Security.Claims;
using aspnetWebApp.Data;
using aspnetWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace aspnetWebApp.Pages;

public class ResumesModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public ResumesModel(ApplicationDbContext db)
    {
        _db = db;
    }

    public List<Student> Students { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string Search { get; set; } = string.Empty;

    [BindProperty(SupportsGet = true)]
    public string SpecialityFilter { get; set; } = string.Empty;

    [BindProperty(SupportsGet = true)]
    public string WorkFormatFilter { get; set; } = string.Empty;

    public List<string> Specialities { get; set; } = new();

    public string? CurrentUserId { get; set; }

    public async Task OnGetAsync()
    {
        CurrentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        // SQLite не умеет сравнивать кириллицу без учёта регистра, поэтому фильтруем в памяти
        var students = await _db.Students.OrderBy(student => student.Id).ToListAsync();

        Specialities = students
            .Select(student => student.Speciality)
            .Where(speciality => !string.IsNullOrWhiteSpace(speciality))
            .Distinct()
            .OrderBy(speciality => speciality, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        // ищем и по имени, и по городу
        var search = Search?.Trim() ?? "";
        Students = students
            .Where(student =>
                search.Length == 0 ||
                student.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                student.City.Contains(search, StringComparison.OrdinalIgnoreCase))
            .Where(student =>
                string.IsNullOrEmpty(WorkFormatFilter) ||
                student.WorkFormat == WorkFormatFilter)
            .Where(student =>
                string.IsNullOrEmpty(SpecialityFilter) ||
                student.Speciality == SpecialityFilter)
            .ToList();
    }
}
