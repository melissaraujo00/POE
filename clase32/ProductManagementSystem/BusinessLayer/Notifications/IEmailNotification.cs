using CommonLayer.Entities;

namespace BusinessLayer.Notifications
{
    public interface IEmailNotification
    {
        void SendEmail(EmailSetting emailSetting);
    }
}