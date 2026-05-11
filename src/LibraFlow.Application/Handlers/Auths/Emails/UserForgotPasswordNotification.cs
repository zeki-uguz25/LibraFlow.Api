using MediatR;
using OpenCrafter.Core.Mailing;
using AppResources = LibraFlow.Application.Resources.Resources;

namespace LibraFlow.Application.Handlers.Auths.Emails;

public class UserForgotPasswordNotification : INotification
{
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public string ResetUrlBase { get; set; } = string.Empty;

    public class UserForgotPasswordNotificationHandler : INotificationHandler<UserForgotPasswordNotification>
    {
        private readonly IMailService _mailService;

        public UserForgotPasswordNotificationHandler(IMailService mailService)
        {
            _mailService = mailService;
        }

        public async Task Handle(UserForgotPasswordNotification notification, CancellationToken cancellationToken)
        {
            var resetUrl = $"{notification.ResetUrlBase}/{notification.Token}";
            await _mailService.SendAsync(new MailRequest
            {
                To = new List<string> { notification.Email },
                Subject = AppResources.ForgotPasswordSubject,
                Body = string.Format(AppResources.ForgotPasswordBody, resetUrl)
            }, cancellationToken);
        }
    }
}
