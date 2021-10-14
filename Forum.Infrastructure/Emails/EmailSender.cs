using Forum.Application.Configuration.Emails;
using System.Threading.Tasks;

namespace Forum.Infrastructure.Emails
{
    public class EmailSender : IEmailSender
    {
        public Task SendEmail()
        {
            return Task.CompletedTask;
        }
    }
}
