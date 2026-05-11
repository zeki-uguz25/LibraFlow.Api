#nullable enable
using System.Globalization;
using System.Resources;

namespace LibraFlow.Application.Resources
{
    internal class Resources
    {
        private static readonly ResourceManager _resourceManager =
            new ResourceManager("LibraFlow.Application.Resources.Resources", typeof(Resources).Assembly);

        private static CultureInfo? _culture;

        public static CultureInfo? Culture
        {
            get => _culture;
            set => _culture = value;
        }

        private static string GetString(string name)
            => _resourceManager.GetString(name, _culture) ?? name;

        public static string UserNotFoundMessage => GetString(nameof(UserNotFoundMessage));
        public static string EmailAlreadyInUseMessage => GetString(nameof(EmailAlreadyInUseMessage));
        public static string IncorrectLoginInformation => GetString(nameof(IncorrectLoginInformation));
        public static string ForgotPasswordSubject => GetString(nameof(ForgotPasswordSubject));
        public static string ForgotPasswordBody => GetString(nameof(ForgotPasswordBody));
        public static string VerifyEmailSubject => GetString(nameof(VerifyEmailSubject));
        public static string VerifyEmailBody => GetString(nameof(VerifyEmailBody));
        public static string BookNotFoundMessage => GetString(nameof(BookNotFoundMessage));
        public static string AuthorNotFoundMessage => GetString(nameof(AuthorNotFoundMessage));
        public static string CategoryNotFoundMessage => GetString(nameof(CategoryNotFoundMessage));
        public static string MemberNotFoundMessage => GetString(nameof(MemberNotFoundMessage));
        public static string LoanNotFoundMessage => GetString(nameof(LoanNotFoundMessage));
        public static string BookNotAvailableMessage => GetString(nameof(BookNotAvailableMessage));
        public static string LoanAlreadyReturnedMessage => GetString(nameof(LoanAlreadyReturnedMessage));
        public static string FineNotFoundMessage => GetString(nameof(FineNotFoundMessage));
        public static string FineAlreadyPaidMessage => GetString(nameof(FineAlreadyPaidMessage));
        public static string SupportTicketNotFoundMessage => GetString(nameof(SupportTicketNotFoundMessage));
    }
}
