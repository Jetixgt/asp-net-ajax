namespace aspnetWebApp.Models;

// варианты ответов для формы резюме: одни и те же на создании, редактировании и проверке на сервере
public static class ResumeOptions
{
    public static readonly string[] Specialities = { "Программирование", "Дизайн", "Маркетинг" };

    public static readonly string[] Courses = { "1 курс", "2 курс", "3 курс", "4 курс" };

    public static readonly (string Value, string Id)[] Technologies =
    {
        ("HTML/CSS", "html"), ("JavaScript", "js"), ("C#", "csharp"), ("Python", "python")
    };

    public static readonly string[] WorkFormats =
    {
        "Стажировка", "Частичная занятость", "Полная занятость", "Удалённая работа"
    };

    public const int AboutMaxLength = 500;

    // ссылка на портфолио необязательна, но если указана — только http или https
    public static bool IsValidUrl(string? value) =>
        string.IsNullOrWhiteSpace(value) ||
        (Uri.TryCreate(value.Trim(), UriKind.Absolute, out var uri) &&
         (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps));
}
