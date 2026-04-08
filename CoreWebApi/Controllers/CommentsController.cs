using CoreWebApi.Application.DTOs.Comments;
using CoreWebApi.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoreWebApi.Controllers;

[ApiController]
[Route("api/articles/{articleId:int}/[controller]")]
[Produces("application/json")]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _service;

    public CommentsController(ICommentService service) => _service = service;

    [HttpGet]
    [Authorize(Policy = "ReadPolicy")]
    [ProducesResponseType(typeof(IEnumerable<CommentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByArticle(int articleId) =>
        Ok(await _service.GetByArticleAsync(articleId));

    [HttpPost]
    [Authorize(Policy = "WritePolicy")]
    [ProducesResponseType(typeof(CommentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Add(int articleId, [FromBody] AddCommentDto dto)
    {
        dto.ArticleId = articleId;
        var created = await _service.AddAsync(dto);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpPatch("{id:int}/approve")]
    [Authorize(Policy = "ModeratePolicy")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Approve(int articleId, int id)
    {
        await _service.ApproveAsync(id);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "DeletePolicy")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int articleId, int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
