using AutoMapper;
using CleanArchWithCQRSandMediator.Application.Blogs.Queries.GetBlogs;
using CleanArchWithCQRSandMediator.Domain.Entity;
using CleanArchWithCQRSandMediator.Domain.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchWithCQRSandMediator.Application.Blogs.Commands.CreateBlog
{
    public class Handler : IRequestHandler<CommandCreate, BlogVm>
    {
        private readonly IBlogRepository _blogRepository;
        private readonly IMapper _mapper;

        public Handler(IBlogRepository blogRepository,IMapper mapper)
        {
            _blogRepository = blogRepository;
            _mapper = mapper;
        }
        public async Task<BlogVm> Handle(CommandCreate request, CancellationToken cancellationToken)
        {
            var blogEntity = new Blog() { Name = request.Name, Author = request.Author, Description = request.Description };
            var result=await _blogRepository.CreateAsync(blogEntity);
            return _mapper.Map<BlogVm>(result);

        }
    }
}
