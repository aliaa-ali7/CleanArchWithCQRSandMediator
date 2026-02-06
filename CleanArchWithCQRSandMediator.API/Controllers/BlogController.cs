using CleanArchWithCQRSandMediator.Application.Blogs.Commands.CreateBlog;
using CleanArchWithCQRSandMediator.Application.Blogs.Commands.DeleteBlog;
using CleanArchWithCQRSandMediator.Application.Blogs.Commands.UpdateBlog;
using CleanArchWithCQRSandMediator.Application.Blogs.Queries.GetBlogById;
using CleanArchWithCQRSandMediator.Application.Blogs.Queries.GetBlogs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchWithCQRSandMediator.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogController : ApiControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var blogs = await Mediator.Send(new Query());
            return Ok(blogs);
        }
        [HttpGet("({id})")]
        public async Task<IActionResult> GetById(int id)
        {
            var blog = await Mediator.Send(new QueryId() { BlogId = id });
            if (blog == null) {return NotFound();}
            return Ok(blog);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CommandCreate command)
        {
            var createdBlog = await Mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id = createdBlog.Id }, createdBlog);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id,CommandUpdate command)
        {
            if (id != command.Id)  BadRequest();
           await Mediator.Send(command);
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
           var result= await Mediator.Send(new CommandDelete { Id = id });
            if (result == 0) NotFound(string.Empty);
            return NoContent();
        }
        }
    }
