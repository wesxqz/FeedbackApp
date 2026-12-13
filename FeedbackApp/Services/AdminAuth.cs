namespace FeedbackApp.Services;

/// <summary>Проверка пароля администратора (учебный вариант).</summary>
public static class AdminAuth
{
    private const string Password = "admin2026";

    public static bool Check(string input) => input == Password;
}
