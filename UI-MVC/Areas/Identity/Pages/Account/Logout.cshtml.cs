// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.Threading.Tasks;
using IP.BL.Domain.Tenant;
using IP.BL.Domain.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace IP.UI.MVC.Areas.Identity.Pages.Account
{
    public class LogoutModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<LogoutModel> _logger;

        public LogoutModel(SignInManager<ApplicationUser> signInManager, ILogger<LogoutModel> logger)
        {
            _signInManager = signInManager;
            _logger = logger;
        }

        public async Task<IActionResult> OnPost(string returnUrl = null)
        {
            //nieuwe code voor logout
            await _signInManager.SignOutAsync();

            var host = Request.Host.Host.ToLower();

            var cookieOptions = new CookieOptions
            {
                Path = "/"
            };
            
            if (host.EndsWith("localtest.me"))
            {
                cookieOptions.Domain = ".localtest.me";
            }

            Response.Cookies.Delete("tenant");
            Response.Cookies.Delete(".IP.Auth", cookieOptions);

            _logger.LogInformation("User logged out.");

            var port = Request.Host.Port;
            var portSuffix = port.HasValue ? $":{port}" : "";
            
            return Redirect($"{Request.Scheme}://{host}{portSuffix}/Identity/Account/Login");
        }
    }
}