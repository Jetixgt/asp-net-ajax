using aspnetWebApp.Data;
using aspnetWebApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace aspnetWebApp.Pages;

// страница "Мой профиль": данные пользователя берутся из базы данных
[Authorize]
public class ProfileModel : PageModel
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProfileModel(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public ApplicationUser Account { get; private set; } = null!;
    public List<Student> Resumes { get; private set; } = new();
    public List<string> Specialities { get; private set; } = new();
    public List<(string Name, int Count)> Technologies { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
            return RedirectToPage("/Account/Login");

        Account = user;

        // резюме пользователя из таблицы Students
        Resumes = await _db.Students
            .Where(student => student.UserId == user.Id)
            .OrderByDescending(student => student.Id)
            .ToListAsync();

        Specialities = Resumes
            .Select(resume => resume.Speciality)
            .Where(speciality => !string.IsNullOrWhiteSpace(speciality))
            .Distinct()
            .ToList();

        Technologies = Resumes
            .SelectMany(resume => resume.Technologies)
            .GroupBy(technology => technology)
            .Select(group => (group.Key, group.Count()))
            .OrderByDescending(item => item.Item2)
            .ThenBy(item => item.Key)
            .ToList();

        return Page();
    }
}
