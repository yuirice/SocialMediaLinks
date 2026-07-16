using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SocialMediaLinks.Models;
using SocialMediaLinks.Options;

namespace SocialMediaLinks.Controllers
{
    [Route("")]
    public class HomeController : Controller
    {
        private readonly SocialMediaLinksOptions _socialMediaLinksOptions;
        public HomeController(IOptions<SocialMediaLinksOptions> socialMediaLinksOptions)
        {
            _socialMediaLinksOptions = socialMediaLinksOptions.Value;
        }
        public IActionResult Index()
        {
            List<Medias> medias = new List<Medias>
            {
                new Medias { Title = "Facebook", Url = _socialMediaLinksOptions.Facebook },
                new Medias { Title = "Instagram", Url = _socialMediaLinksOptions.Instagram },
                new Medias { Title = "Twitter", Url = _socialMediaLinksOptions.Twitter },
                new Medias { Title = "Youtube", Url = _socialMediaLinksOptions.Youtube }
            };
            ViewBag.Medias = medias;

            return View();
        }
    }
}
