using System.Net;
using System.Net.Mail;

namespace DealerSystem.Services
{
    public class EmailService
    {
        private readonly string _email = "andersondelarosalebron@gmail";
        private readonly string _appPassword = "jharolin"; // ⚠️ poner App Password de Google

        public void Enviar(string destino, string asunto, string mensaje)
        {
            var client = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential(_email, _appPassword),
                EnableSsl = true
            };

            var mail = new MailMessage
            {
                From = new MailAddress(_email),
                Subject = asunto,
                Body = mensaje,
                IsBodyHtml = true
            };

            mail.To.Add(destino);

            client.Send(mail);
        }
    }
}