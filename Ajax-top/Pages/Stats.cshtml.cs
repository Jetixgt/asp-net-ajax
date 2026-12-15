using aspnetWebApp.Data;
using aspnetWebApp.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace aspnetWebApp.Pages;

// страница «Статистика доски»: сводка по всем резюме из базы данных
public class StatsModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public StatsModel(ApplicationDbContext db)
    {
        _db = db;
    }

    public record StatRow(string Label, int Count);

    public int ResumeCount { get; private set; }
    public int AuthorCount { get; private set; }
    public int CityCount { get; private set; }

    public List<StatRow> BySpeciality { get; private set; } = new();
    public List<StatRow> ByCourse { get; private set; } = new();
    public List<StatRow> ByWorkFormat { get; private set; } = new();
    public List<StatRow> ByTechnology { get; private set; } = new();
    public List<StatRow> TopCities { get; private set; } = new();

    public async Task OnGetAsync()
    {
        var resumes = await _db.Students.AsNoTracking().ToListAsync();

        ResumeCount = resumes.Count;
        AuthorCount = resumes.Select(resume => resume.UserId).Distinct().Count();

        // города сравниваем без учёта регистра: «москва» и «Москва» — один город
        var cities = resumes
            .Where(resume => !string.IsNullOrWhiteSpace(resume.City))
            .GroupBy(resume => resume.City.Trim(), StringComparer.CurrentCultureIgnoreCase)
            .Select(group => new StatRow(group.First().City.Trim(), group.Count()))
            .OrderByDescending(row => row.Count)
            .ThenBy(row => row.Label)
            .ToList();
        CityCount = cities.Count;
        TopCities = cities.Take(5).ToList();

        // для списков с фиксированными вариантами показываем и нули — так видно, кого не хватает
        BySpeciality = CountByOptions(ResumeOptions.Specialities, resumes.Select(resume => resume.Speciality));
        ByCourse = CountByOptions(ResumeOptions.Courses, resumes.Select(resume => resume.Course));
        ByWorkFormat = CountByOptions(ResumeOptions.WorkFormats, resumes.Select(resume => resume.WorkFormat));
        ByTechnology = CountByOptions(
                ResumeOptions.Technologies.Select(technology => technology.Value),
                resumes.SelectMany(resume => resume.Technologies))
            .OrderByDescending(row => row.Count)
            .ToList();
    }

    // доля строки от самой большой в группе, в процентах — для ширины полоски
    public static int Percent(StatRow row, IEnumerable<StatRow> rows)
    {
        var max = rows.Select(item => item.Count).DefaultIfEmpty(0).Max();
        return max == 0 ? 0 : (int)Math.Round(row.Count * 100.0 / max);
    }

    private static List<StatRow> CountByOptions(IEnumerable<string> options, IEnumerable<string> values)
    {
        var counts = values
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .GroupBy(value => value)
            .ToDictionary(group => group.Key, group => group.Count());

        return options
            .Select(option => new StatRow(option, counts.GetValueOrDefault(option)))
            .ToList();
    }
}
