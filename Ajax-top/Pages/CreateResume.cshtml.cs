using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using aspnetWebApp.Data;
using aspnetWebApp.Models;

namespace aspnetWebApp.Pages;

// создавать резюме могут только вошедшие пользователи
[Authorize]
public class CreateResumeModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public CreateResumeModel(ApplicationDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public string Name { get; set; } = "";
    [BindProperty]
    public string Phone { get; set; } = "";
    [BindProperty]
    public string Email { get; set; } = "";
    [BindProperty]
    public string Speciality { get; set; } = "";
    [BindProperty]
    public string Course { get; set; } = "";
    [BindProperty]
    public string BirthDate { get; set; } = "";
    [BindProperty]
    public string[] Technologies { get; set; } = Array.Empty<string>();

    // новые поля
    [BindProperty]
    public string City { get; set; } = "";
    [BindProperty]
    public string WorkFormat { get; set; } = "";
    [BindProperty]
    public string About { get; set; } = "";
    [BindProperty]
    public string PortfolioUrl { get; set; } = "";

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // проверяем поля и на сервере: запрос можно отправить и в обход формы
        var missing = new List<string>();
        if (string.IsNullOrWhiteSpace(Name)) missing.Add("имя");
        if (string.IsNullOrWhiteSpace(Phone)) missing.Add("телефон");
        if (string.IsNullOrWhiteSpace(Email)) missing.Add("email");
        if (string.IsNullOrWhiteSpace(City)) missing.Add("город");
        if (string.IsNullOrWhiteSpace(Speciality)) missing.Add("специальность");
        if (string.IsNullOrWhiteSpace(Course)) missing.Add("курс");
        if (string.IsNullOrWhiteSpace(WorkFormat)) missing.Add("формат работы");
        if (string.IsNullOrWhiteSpace(BirthDate)) missing.Add("дата рождения");
        if (missing.Count > 0)
        {
            return Error("Заполни поля: " + string.Join(", ", missing) + ".");
        }

        if (!new EmailAddressAttribute().IsValid(Email.Trim()))
            return Error("Укажи корректный email.");
        if (!ResumeOptions.Specialities.Contains(Speciality))
            return Error("Выбери специальность из списка.");
        if (!ResumeOptions.Courses.Contains(Course))
            return Error("Выбери курс из списка.");
        if (!ResumeOptions.WorkFormats.Contains(WorkFormat))
            return Error("Выбери формат работы из списка.");
        if ((About ?? "").Trim().Length > ResumeOptions.AboutMaxLength)
            return Error($"Рассказ о себе должен быть не длиннее {ResumeOptions.AboutMaxLength} символов.");
        if (!ResumeOptions.IsValidUrl(PortfolioUrl))
            return Error("Ссылка на портфолио должна начинаться с http:// или https://.");

        var allowedTechnologies = ResumeOptions.Technologies.Select(t => t.Value).ToArray();

        var student = new Student
        {
            Name = Name.Trim(),
            Phone = Phone.Trim(),
            Email = Email.Trim(),
            Speciality = Speciality,
            Course = Course,
            BirthDate = BirthDate,
            Technologies = Technologies.Where(allowedTechnologies.Contains).Distinct().ToArray(),
            City = City.Trim(),
            WorkFormat = WorkFormat,
            About = (About ?? "").Trim(),
            PortfolioUrl = (PortfolioUrl ?? "").Trim(),
            UserId = CurrentUserId
        };

        _db.Students.Add(student);
        await _db.SaveChangesAsync();

        return new JsonResult(ToDto(student));
    }

    // резюме текущего пользователя
    public async Task<IActionResult> OnGetStudentsAsync()
    {
        var students = await _db.Students
            .Where(student => student.UserId == CurrentUserId)
            .OrderBy(student => student.Id)
            .ToListAsync();

        return new JsonResult(students.Select(ToDto));
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var student = await _db.Students
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == CurrentUserId);
        if (student == null)
        {
            return new JsonResult(new
            {
                success = false,
                message = "Резюме не найдено"
            });
        }

        _db.Students.Remove(student);
        await _db.SaveChangesAsync();
        return new JsonResult(new
        {
            success = true
        });
    }

    private static BadRequestObjectResult Error(string message) =>
        new(new { success = false, message });

    private static object ToDto(Student s) => new
    {
        s.Id,
        s.Name,
        s.Phone,
        s.Email,
        s.Speciality,
        s.Course,
        s.BirthDate,
        s.Technologies,
        s.City,
        s.WorkFormat,
        s.About,
        s.PortfolioUrl
    };
}
