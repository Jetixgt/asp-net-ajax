using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace aspnetWebApp.Models;

public class Student
{
    private static readonly CultureInfo Russian = new("ru-RU");

    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string Speciality { get; set; } = "";
    public string Course { get; set; } = "";
    public string BirthDate { get; set; } = "";
    public string[] Technologies { get; set; } = Array.Empty<string>();

    // новые поля резюме
    public string City { get; set; } = "";
    public string WorkFormat { get; set; } = "";
    public string About { get; set; } = "";
    public string PortfolioUrl { get; set; } = "";

    public string UserId { get; set; } = "";
    public ApplicationUser? User {get; set; }

    // дата рождения в виде «12 марта 2005»; в базу не сохраняется
    [NotMapped]
    public string BirthDateText =>
        DateTime.TryParse(BirthDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date.ToString("d MMMM yyyy", Russian)
            : BirthDate;

    // «2 курс, Москва» — город показываем, только если он указан
    [NotMapped]
    public string CourseAndCity =>
        string.Join(", ", new[] { Course, City }.Where(part => !string.IsNullOrWhiteSpace(part)));

    // ссылка без http(s):// для красивого показа
    [NotMapped]
    public string PortfolioText =>
        PortfolioUrl.Replace("https://", "").Replace("http://", "").TrimEnd('/');
}
