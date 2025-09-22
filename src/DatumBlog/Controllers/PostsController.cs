using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using DatumBlog.Application.Services;
using DatumBlog.Application.Dtos;

namespace DatumBlog.Controllers;

[ApiController]
[Route("posts")]
public class PostsController : ControllerBase
{
    private readonly IPostService _posts;
    public PostsController(IPostService posts) => _posts = posts;

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> List() => Ok((await _posts.ListAsync()).Value);

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> Get(int id)
    {
        var result = await _posts.GetAsync(id);
        return result.IsSuccess ? Ok(result.Value) : NotFound();
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreatePostRequest req)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _posts.CreateAsync(req, userId);
        return result.IsSuccess
            ? Created($"/posts/{result.Value!.Id}", result.Value)
            : BadRequest(new { error = result.ErrorMessage });
    }

    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePostRequest req)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _posts.UpdateAsync(id, req, userId);
        if (!result.IsSuccess)
        {
            if (result.ErrorMessage == PostService.ErrorNotOwner) return Forbid();
            if (result.ErrorMessage == PostService.ErrorNotFound) return NotFound();
            return BadRequest(new { error = result.ErrorMessage });
        }
        return Ok(result.Value);
    }

    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _posts.DeleteAsync(id, userId);
        if (!result.IsSuccess)
        {
            if (result.ErrorMessage == PostService.ErrorNotOwner) return Forbid();
            if (result.ErrorMessage == PostService.ErrorNotFound) return NotFound();
            return BadRequest(new { error = result.ErrorMessage });
        }
        return NoContent();
    }
}
