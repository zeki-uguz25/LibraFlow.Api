using LibraFlow.Application.Abstractions.Repositories;
using MediatR;
using OpenCrafter.Core.Mailing;
using AppResources = LibraFlow.Application.Resources.Resources;

namespace LibraFlow.Application.Handlers.Auths.Emails;

public class UserVerifyEmailNotification : INotification
{
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public string VerifyUrlBase { get; set; } = string.Empty;

    public class UserVerifyEmailNotificationHandler : INotificationHandler<UserVerifyEmailNotification>
    {
        private readonly IMailService _mailService;

        public UserVerifyEmailNotificationHandler(IMailService mailService)
        {
            _mailService = mailService;
        }

        public async Task Handle(UserVerifyEmailNotification notification, CancellationToken cancellationToken)
        {
            var verifyUrl = $"{notification.VerifyUrlBase}/{notification.Token}";
            await _mailService.SendAsync(new MailRequest
            {
                To = new List<string> { notification.Email },
                Subject = AppResources.VerifyEmailSubject,
                Body = string.Format(AppResources.VerifyEmailBody, verifyUrl)
            }, cancellationToken);
        }
    }
}
