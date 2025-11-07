using PortifolioCaio.api.Models;
using System.Net;
using System.Net.Mail;

namespace PortifolioCaio.api.Services
{
    public class ContactService
    {
        private readonly IConfiguration _config;
        public ContactService(IConfiguration config)
        {
            _config = config;                
        }
        public bool SendContact(Contact contact)
        {
            try
            {
                var smtpHost = _config["Email:SmtpHost"];
                var smtpPort = int.Parse(_config["Email:SmtpPort"] ?? "587");
                var smtpUser = _config["Email:Username"];
                var smtpPass = _config["Email:Password"];
                var from = _config["Email:From"];
                var to = _config["Email:To"];

                using (var smtpClient = new SmtpClient(smtpHost))
                {
                    smtpClient.Port = smtpPort;
                    smtpClient.Credentials = new NetworkCredential(smtpUser, smtpPass);
                    smtpClient.EnableSsl = true;

                    var mail = new MailMessage
                    {
                        From = new MailAddress(from, "Formulário do Portfólio"),
                        Subject = $"Contato de {contact.Name}",
                        Body = $@"
                            Olá! Você recebeu uma nova mensagem de contato.
                            🧍 Nome: {contact.Name}
                            📧 E-mail: {contact.Email}

                            📩 Mensagem:
                            {contact.Message}

                            📅 Enviado em: {contact.SentAt}
                        ",
                        IsBodyHtml = false
                    };

                    mail.To.Add(to);
                    smtpClient.Send(mail);
                }
                return true;
            }
            catch (Exception ex) 
            {
                Console.WriteLine($"Erro ao enviar e-mail: {ex.Message}"); ;
                return false;
            };
        }
    }
}
