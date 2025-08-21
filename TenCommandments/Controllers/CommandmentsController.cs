using Microsoft.AspNetCore.Mvc;
using TenCommandments.Models;

namespace TenCommandments.Controllers
{
    public class CommandmentsController : Controller
    {
        public IActionResult Index()
        {
            List<Commandment> commandments = new List<Commandment>
            {
                new Commandment
                {
                    Id = 1,
                    Title = "No Other Gods",
                    Description = "You shall have no other gods before me.",
                    BibleReference = "Exodus 20:3"
                },
                new Commandment
                {
                    Id = 2,
                    Title = "No Idols",
                    Description = "You shall not make for yourself an idol.",
                    BibleReference = "Exodus 20:4-6"
                },
                new Commandment
                {
                    Id = 3,
                    Title = "Do Not Misuse God's Name",
                    Description = "You shall not misuse the name of the LORD your God.",
                    BibleReference = "Exodus 20:7"
                },
                new Commandment
                {
                    Id = 4,
                    Title = "Keep the Sabbath Holy",
                    Description = "Remember the Sabbath day by keeping it holy.",
                    BibleReference = "Exodus 20:8-11"
                },
                new Commandment
                {
                    Id = 5,
                    Title = "Honor Your Father and Mother",
                    Description = "Honor your father and your mother.",
                    BibleReference = "Exodus 20:12"
                },
                new Commandment
                {
                    Id = 6,
                    Title = "Do Not Murder",
                    Description = "You shall not murder.",
                    BibleReference = "Exodus 20:13"
                },
                new Commandment
                {
                    Id = 7,
                    Title = "Do Not Commit Adultery",
                    Description = "You shall not commit adultery.",
                    BibleReference = "Exodus 20:14"
                },
                new Commandment
                {
                    Id = 8,
                    Title = "Do Not Steal",
                    Description = "You shall not steal.",
                    BibleReference = "Exodus 20:15"
                },
                new Commandment
                {
                    Id = 9,
                    Title = "Do Not Give False Testimony",
                    Description = "You shall not give false testimony against your neighbor.",
                    BibleReference = "Exodus 20:16"
                },
                new Commandment
                {
                    Id = 10,
                    Title = "Do Not Covet",
                    Description = "You shall not covet your neighbor's house, wife, or possessions.",
                    BibleReference = "Exodus 20:17"
                }
            };

            return View(commandments);
        }

        public IActionResult Detail(int id)
        {
            // For simplicity, we'll just get the commandment by ID
            // In a real application, you'd get this from a database
            List<Commandment> commandments = GetCommandments();
            Commandment commandment = commandments.Find(c => c.Id == id);

            if (commandment == null)
            {
                return NotFound();
            }

            return View(commandment);
        }

        private List<Commandment> GetCommandments()
        {
            // This is a helper method to get the commandments
            // In a real app, you'd get this from a database
            return new List<Commandment>
            {
                new Commandment { Id = 1, Title = "No Other Gods", Description = "You shall have no other gods before me.", BibleReference = "Exodus 20:3" },
                new Commandment { Id = 2, Title = "No Idols", Description = "You shall not make for yourself an idol.", BibleReference = "Exodus 20:4-6" },
                new Commandment { Id = 3, Title = "Do Not Misuse God's Name", Description = "You shall not misuse the name of the LORD your God.", BibleReference = "Exodus 20:7" },
                new Commandment { Id = 4, Title = "Keep the Sabbath Holy", Description = "Remember the Sabbath day by keeping it holy.", BibleReference = "Exodus 20:8-11" },
                new Commandment { Id = 5, Title = "Honor Your Father and Mother", Description = "Honor your father and your mother.", BibleReference = "Exodus 20:12" },
                new Commandment { Id = 6, Title = "Do Not Murder", Description = "You shall not murder.", BibleReference = "Exodus 20:13" },
                new Commandment { Id = 7, Title = "Do Not Commit Adultery", Description = "You shall not commit adultery.", BibleReference = "Exodus 20:14" },
                new Commandment { Id = 8, Title = "Do Not Steal", Description = "You shall not steal.", BibleReference = "Exodus 20:15" },
                new Commandment { Id = 9, Title = "Do Not Give False Testimony", Description = "You shall not give false testimony against your neighbor.", BibleReference = "Exodus 20:16" },
                new Commandment { Id = 10, Title = "Do Not Covet", Description = "You shall not covet your neighbor's house, wife, or possessions.", BibleReference = "Exodus 20:17" }
            };
        }
    }
}
