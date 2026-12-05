using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TradeLink.Data;
using TradeLink.Models;

namespace TradeLink.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;

        public AccountController(AppDbContext db)
        {
            _db = db;
        }

        // ---------- Log in ----------

        [HttpGet]
        public IActionResult Login()
        {
            // already logged in, go straight to the home page
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // TODO: find the User by Email / MobileNumber, check PasswordHash,
            // make sure IsVerified is true and IsSuspended / DeletedAt are not set,
            // then sign the user in and redirect.
            ModelState.AddModelError(string.Empty, "Log in isn't connected yet.");
            return View(model);
        }

        // ---------- Sign up ----------

        [HttpGet]
        public async Task<IActionResult> SignUp()
        {
            return View(new SignUpViewModel { Trades = await LoadTradesAsync() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignUp(SignUpViewModel model)
        {
            var trades = await LoadTradesAsync();

            // only Customer and Tradesman can be picked on this form
            if (model.Role == UserRole.Admin)
            {
                ModelState.AddModelError(nameof(model.Role), "Choose a type of user.");
            }

            if (model.Role == UserRole.Tradesman &&
                !model.SelectedTradeIds.Any(id => trades.Any(t => t.Id == id)))
            {
                ModelState.AddModelError(nameof(model.SelectedTradeIds), "Pick at least one trade.");
            }

            if (!ModelState.IsValid)
            {
                model.Trades = trades;
                return View(model);
            }

            // TODO: create the unverified User with PasswordHash set from model.Password
            // (hash it, never store the plain text), plus TradesmanProfile + TradesmanTrade rows
            // for tradesmen, generate an OtpCode and send it, then continue to the OTP step.
            return RedirectToAction(nameof(Otp));
        }

        // ---------- OTP ----------

        [HttpGet]
        public IActionResult Otp()
        {
            return View(new OtpViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Otp(OtpViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // TODO: check the OtpCode (ExpiresAt, Attempts), set User.IsVerified = true,
            // then sign the user in and redirect.
            ModelState.AddModelError(string.Empty, "Verification isn't connected yet.");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ResendOtp()
        {
            // TODO: create and send a new OtpCode.
            TempData["Notice"] = "Sending a new code isn't connected yet.";
            return RedirectToAction(nameof(Otp));
        }

        // ---------- helpers ----------

        // Uses the Trades table (seeded with Plumber ... Welder). If the database
        // has not been migrated yet, fall back to the same six seeded names so the page still renders.
        private async Task<List<Trade>> LoadTradesAsync()
        {
            try
            {
                var trades = await _db.Trades
                    .Where(t => t.IsActive)
                    .OrderBy(t => t.Id)
                    .ToListAsync();

                if (trades.Count > 0)
                {
                    return trades;
                }
            }
            catch (Exception)
            {
                // fall through to the seeded names below
            }

            return new List<Trade>
            {
                new Trade { Id = 1, Name = "Plumber" },
                new Trade { Id = 2, Name = "Electrician" },
                new Trade { Id = 3, Name = "Carpenter" },
                new Trade { Id = 4, Name = "Painter" },
                new Trade { Id = 5, Name = "Mason" },
                new Trade { Id = 6, Name = "Welder" }
            };
        }
    }
}