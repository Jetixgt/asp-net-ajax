using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using aspnetWebApp.Data;
using aspnetWebApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace aspnetWebApp.Pages;

// редактировать может только автор резюме
[Authorize]
public class EditResumeModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public EditResumeModel(ApplicationDbContext db)
    {
        _db = db;
    }

    public Student? Resume { get; private set; }

    // резюме существует, но принадлежит другому пользователю
    public bool IsForeign { get; private set; }

    [BindProperty]
    [Required(ErrorMessage = "Укажите имя.")]
    public string Name { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Укажите номер телефона.")]
    public string Phone { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Укажите email.")]
    [EmailAddress(ErrorMessage = "Укажите корректный email.")]
    public string Email { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Выберите специальность.")]
    public string Speciality { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Выберите курс.")]
    public string Course { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Укажите дату рождения.")]
    public string BirthDate { get; set; } = string.Empty;

    [BindProperty]
    public string[] Technologies { get; set; } = Array.Empty<string>();

    [BindProperty]
    [Required(ErrorMessage = "Укажите город.")]
    [StringLength(60, ErrorMessage = "Название города слишком длинное.")]
    public string City { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Выберите формат работы.")]
    public string WorkFormat { get; set; } = string.Empty;

    [BindProperty]
    [StringLength(ResumeOptions.AboutMaxLength, ErrorMessage = "Не больше 500 символов.")]
    public string? About { get; set; }

    [BindProperty]
    [Url(ErrorMessage = "Ссылка должна начинаться с http:// или https://.")]
    public string? PortfolioUrl { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var result = await LoadResumeAsync(id);
        if (result is not null)
        {
            return result;
        }

        Name = Resume!.Name;
        Phone = Resume.Phone;
        Email = Resume.Email;
        Speciality = Resume.Speciality;
        Course = Resume.Course;
        BirthDate = Resume.BirthDate;
        Technologies = Resume.Technologies;
        City = Resume.City;
        WorkFormat = Resume.WorkFormat;
        About = Resume.About;
        PortfolioUrl = Resume.PortfolioUrl;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var result = await LoadResumeAsync(id);
        if (result is not null)
        {
            return result;
        }

        // значения из списков проверяем на сервере: форму можно подделать
        if (!ResumeOptions.Specialities.Contains(Speciality))
            ModelState.AddModelError(nameof(Speciality), "Выберите специальность из списка.");
        if (!ResumeOptions.Courses.Contains(Course))
            ModelState.AddModelError(nameof(Course), "Выберите курс из списка.");
        if (!ResumeOptions.WorkFormats.Contains(WorkFormat))
            ModelState.AddModelError(nameof(WorkFormat), "Выберите формат работы из списка.");
        if (!ResumeOptions.IsValidUrl(PortfolioUrl))
            ModelState.AddModelError(nameof(PortfolioUrl), "Ссылка должна начинаться с http:// или https://.");

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var allowedTechnologies = ResumeOptions.Technologies.Select(t => t.Value).ToArray();

        Resume!.Name = Name.Trim();
        Resume.Phone = Phone.Trim();
        Resume.Email = Email.Trim();
        Resume.Speciality = Speciality;
        Resume.Course = Course;
        Resume.BirthDate = BirthDate;
        Resume.Technologies = Technologies.Where(allowedTechnologies.Contains).Distinct().ToArray();
        Resume.City = City.Trim();
        Resume.WorkFormat = WorkFormat;
        Resume.About = (About ?? "").Trim();
        Resume.PortfolioUrl = (PortfolioUrl ?? "").Trim();
        await _db.SaveChangesAsync();

        return RedirectToPage("/Resume", new { id = Resume.Id });
    }

    // ищем резюме: нет такого — 404, чужое — 403 и понятное сообщение
    private async Task<IActionResult?> LoadResumeAsync(int id)
    {
        var resume = await _db.Students.FirstOrDefaultAsync(student => student.Id == id);
        if (resume is null)
        {
            return NotFound();
        }

        Resume = resume;
        if (resume.UserId != User.FindFirstValue(ClaimTypes.NameIdentifier))
        {
            IsForeign = true;
            Response.StatusCode = StatusCodes.Status403Forbidden;
            return Page();
        }

        return null;
    }
}
