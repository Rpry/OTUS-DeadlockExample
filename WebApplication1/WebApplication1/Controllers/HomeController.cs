using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Razor.Generator;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            Console.WriteLine(SynchronizationContext.Current);
            Console.WriteLine(GetTitleAsync().Result);
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }

        private static async Task<string> GetTitleAsync()
        {
            await Task.Delay(1000).ConfigureAwait(true);
            //метод должен заканчиваться в исходном потоке,
            //но тот заблокирован ожиданием Result 
            return "abc";
        }
    }
}