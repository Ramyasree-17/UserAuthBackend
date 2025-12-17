using System.Net;
using System.Net.Mail;

namespace USE_UserAuth.Services
{
    public class OtpService
    {
        public string GenerateOtp()
        {
            return new Random().Next(100000, 999999).ToString();
        }

        public void SendEmail(string toEmail, string otp)
        {
            var smtp = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential("yourgmail@gmail.com", "app-password"),
                EnableSsl = true
            };

            var mail = new MailMessage("yourgmail@gmail.com", toEmail)
            {
                Subject = "Your OTP",
                Body = $"Your OTP is {otp}"
            };

            smtp.Send(mail);
        }
    }
}
