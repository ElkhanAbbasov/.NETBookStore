using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BookstoreMVC.Models;

namespace BookstoreMVC.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult View1()
    {
        object model = "View1 view returned with this string Model " +
            "object from View1 action.";

        ViewBag.Text = "Extra string text other than the Model " +
            "object is carried via ViewData dictionary from View1 action.";

        return View(model);
    }

    // The route of the action is /Home/View2.
    public IActionResult View2()
    {
        // Way 1:
        //string model = "View1 view returned with this string Model " +
        // "object from View2 action.";
        // Way 2: var can be used instead of types if there is an assignment.
        var model = "View1 view returned with this string Model " +
        "object from View2 action.";
        return View("View1", model);
    }
    // The route of the action is /Home/Content1.
    public IActionResult Content1()
    {
        return Content("Plain string text content returned from " +
        "Content1 action."); // Optionally text/plain and Encoding.UTF8
                             // parameters (for Turkish character problems)
                             // can be provided.
    }
    // The route of the action is /Home/Content2.
    public IActionResult Content2()
    {
        return Content("<b>String HTML content returned from " +
        "Content2 action.</b>", "text/html"); // Optionally Encoding.UTF8
                                              // parameter (for Turkish
                                              // character problems) can be
                                              // provided.
    }
    // The route of the action is /Home/Redirect1.
    public IActionResult Redirect1()
    {
        // If a view is returned from an action, extra data may be sent
        // to the view via ViewData (ViewBag) dictionary.
        // If a redirection to another action occurs in the action,
        // data may be sent to the redirected action then the
        // redirected action's view via TempData dictionary.
        TempData["Message"] = "Message string is carried from Redirect1 action " +
        "to the View1 action, therefore View1 action's returned view " +
        "via TempData dictionary.";
        // Way 1:
        //return RedirectToAction("View1", "Home");
        // Way 2:
        //return RedirectToAction("View1");
        // Way 3:
        return RedirectToAction(nameof(View1)); // nameof returns the string
                                                // representation of the View1
                                                // method and can also be used for
                                                // classes, class properties, etc.
    }
    // The route of the action is /Home/NotFound1.
    public IActionResult NotFound1()
    {
        // Logs a warning message to the Kestrel Console or Visual Studio Output
        // window. LogError, LogInformation, LogDebug, LogCritical and LogTrace
        // methods can also be used. Logging is optional, therefore ILogger
        // instance doesn't need to be injected in every controller.
        _logger.LogWarning("Home controller NotFound1 action is executed.");
        return NotFound("Message string returned from the NotFound1 action.");
        // Returns HTTP 404 Not Found status code, parameter is optional.
    }
    // The route of the action is /Home/Privacy.
    public IActionResult Privacy()
    {
        return View(); // Will return the Privacy.cshtml view under
                       // Views/Home folder.
    }
    // This action is used for displaying error information of the operations.
    // ResponseCache is an attribute used for disabling response caching for this
    // action so that every request gets a fresh result.
    // Attributes gain new features to the methods, properties, classes, etc.
    // they are applied to.
    // The route of the action is /Home/Error.
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None,
    NoStore = true)]
    public IActionResult Error() // Will return the Error.cshtml view under
                                 // Views/Shared folder sending the Model object
                                 // as type ErrorViewModel class.
    {
        return View(new ErrorViewModel
        {
            // Set RequestId to the current activity's ID if available, otherwise
            // uses the HTTP request's unique trace identifier.
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}