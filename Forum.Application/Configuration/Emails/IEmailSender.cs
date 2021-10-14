using System.Threading.Tasks;

namespace Forum.Application.Configuration.Emails
{
    public interface IEmailSender
    {
        Task SendEmail();
    }
}
