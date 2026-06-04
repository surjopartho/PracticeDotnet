using Microsoft.AspNetCore.Mvc;

namespace MapMethod.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {

            ViewData["data"] = "Surjo Sharothy";
            ViewData["data1"] = 25;
            ViewData["data2"] = "Mohanta";
            ViewData["data3"] = "Sharothy mohanta ";
            ViewData["data4"] = DateTime.Now.ToLongDateString();


            string[] arr = { "Ppp", "jjj", "aaaaa" };
            ViewData["data5"] = arr;
            
            
            return View();
        }
        public IActionResult About()
        {
            return View();
        }
        public IActionResult Contact ()
        {
            return View();

        }
    }
}
 