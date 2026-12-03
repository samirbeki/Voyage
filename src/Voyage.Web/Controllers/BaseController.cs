using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Voyage.Common.Messages;

namespace Voyage.Web.Controllers
{
    public class BaseController : Controller
    {
        protected string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }

        protected bool IsAjaxRequest()
        {
            return Request.Headers.XRequestedWith == "XMLHttpRequest";
        }

        protected string FirstModelError(string fallback)
        {
            return ModelState.Values
                .SelectMany(entry => entry.Errors)
                .Select(error => error.ErrorMessage)
                .FirstOrDefault(message => !string.IsNullOrWhiteSpace(message))
                ?? fallback;
        }

        protected void ValidateMoney(string key, decimal? value, string decimalsMessage)
        {
            var rawValue = ModelState[key]?.AttemptedValue;

            if (!string.IsNullOrEmpty(rawValue) && rawValue.Contains(','))
            {
                ModelState.AddModelError(key, ErrorMessages.DecimalFormat);
            }
            else if (value.HasValue && decimal.Round(value.Value, 2) != value.Value)
            {
                ModelState.AddModelError(key, decimalsMessage);
            }
        }
    }
}