using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using SchoolWebsite.Models;
using SchoolWebsite.Services;
using BCrypt.Net;
using System.ComponentModel.DataAnnotations;

namespace SchoolWebsite.Controllers
{
    public class ProfileController : BaseController
    {
        private readonly MongoDbService _mongoDbService;

        public ProfileController(MongoDbService mongoDbService)
        {
            _mongoDbService = mongoDbService;
        }

        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var user = await _mongoDbService.Users
                .Find(u => u.Id == CurrentUserId)
                .FirstOrDefaultAsync();

            if (user == null)
                return NotFound();

            var model = new EditProfileViewModel
            {
                Name = user.Name,
                Email = user.Email
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _mongoDbService.Users
                .Find(u => u.Id == CurrentUserId)
                .FirstOrDefaultAsync();

            if (user == null)
                return NotFound();

            // Check if email is already taken by another user
            if (model.Email != user.Email)
            {
                var existingUser = await _mongoDbService.Users
                    .Find(u => u.Email == model.Email && u.Id != CurrentUserId)
                    .FirstOrDefaultAsync();

                if (existingUser != null)
                {
                    ModelState.AddModelError("Email", "Email is already taken");
                    return View(model);
                }
            }

            user.Name = model.Name;
            user.Email = model.Email;

            // Update password if provided
            if (!string.IsNullOrEmpty(model.NewPassword))
            {
                if (!BCrypt.Net.BCrypt.Verify(model.CurrentPassword, user.PasswordHash))
                {
                    ModelState.AddModelError("CurrentPassword", "Current password is incorrect");
                    return View(model);
                }

                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
            }

            await _mongoDbService.Users.ReplaceOneAsync(u => u.Id == CurrentUserId, user);

            // Update session data
            HttpContext.Session.SetString("UserName", user.Name);

            TempData["Success"] = "Profile updated successfully";
            return RedirectToAction("Edit");
        }
    }
}