using assignment_4.Data;
using assignment_4.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace assignment_4.Controllers;

public class BlogController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public BlogController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: Blog/Index
    
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var posts = await _context.BlogPosts
            .Include(p => p.User)
            .OrderByDescending(p => p.Timestamp)
            .ToListAsync();
        return View(posts);
    }

    // GET: Blog/Add
    [HttpGet]
    [Authorize]  //Restricts access to authorized users only
    public IActionResult Add()
    {
        return View();
    }

    // POST: Blog/Add
    [HttpPost]
    //[Authorize]  //Restricts access to authorized users only
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(BlogPost model)
    {
        if (ModelState.IsValid)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized(); //401
            }

            // Set the UserId and Timestamp after validation
            model.UserId = user.Id;
            model.Timestamp = DateTime.Now;

            _context.BlogPosts.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(model); // If invalid, return the form with validation errors
    }
    // GET: Blog/Edit
    [HttpGet]
    [Authorize]  //Restricts access to authorized users only

    public async Task<IActionResult> Edit(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        var post = await _context.BlogPosts.FindAsync(id);

        //check if post exist
        if (post == null)
        {
            return Unauthorized();  //404 not found
        }
        
        // Check if user owns the post
        if (post.UserId != user.Id)
        {
            return Unauthorized(); //401 Unauthorized
        }

        return View(post);
    }

    // POST: Blog/Edit
    [HttpPost]
    [Authorize]  //Restricts access to authorized users only
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BlogPost model)
    {
        //check if model and post have matching IDs
        if (id != model.Id)
        {
            return NotFound(); //400 Not matching, "Bad request"
        }

        var post = await _context.BlogPosts.FindAsync(id);

        //check if post exist
        if (post == null)
        {
            return Unauthorized();  //404 not found
        }
        
        // Check if user owns the post
        if (post.UserId != _userManager.GetUserId(User))
        {
            return Unauthorized(); //401 Unauthorized
        }

        if (ModelState.IsValid)
        {
            post.Title = model.Title;
            post.Summary = model.Summary;
            post.Content = model.Content;
            post.Timestamp = DateTime.Now; // Update the timestamp when editing

            _context.BlogPosts.Update(post);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }
}
