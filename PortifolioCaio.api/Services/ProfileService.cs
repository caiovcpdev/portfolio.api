using PortifolioCaio.api.Models;

namespace PortifolioCaio.api.Services
{
    public class ProfileService
    {
        public Profile GetProfile() => new Profile 
        {
            Name = "Caio Vinicius",
            Role = "Desenvolvedor Fullstack",
            Summary = "Sou desenvolvedor fullstack com experiência em .NET, Angular, SQL e Docker. Apaixonado por criar soluções completas e bem estruturadas.",
            Linkedin = "https://www.linkedin.com/in/caiovcpdev",
            Github = "https://github.com/caiovcpdev"
        };
    }
}
