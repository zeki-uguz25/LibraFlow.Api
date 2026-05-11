using Microsoft.AspNetCore.Http;

namespace OpenCrafter.Core.Translation;

public class LanguageMiddleware
{
    private readonly RequestDelegate _next;

    public LanguageMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ITranslationContext translationContext)
    {
        var language = context.Request.Headers["Accept-Language"].FirstOrDefault() ?? "en";
        language = language.Split(',')[0].Split('-')[0].ToLowerInvariant();

        if (translationContext is TranslationContext tc)
        {
            tc.Language = language switch
            {
                "tr" => "tr",
                "de" => "de",
                "fr" => "fr",
                _ => "en"
            };
        }

        await _next(context);
    }
}
