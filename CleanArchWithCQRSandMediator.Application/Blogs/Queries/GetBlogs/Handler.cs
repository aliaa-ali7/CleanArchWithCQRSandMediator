using AutoMapper;
using CleanArchWithCQRSandMediator.Domain.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchWithCQRSandMediator.Application.Blogs.Queries.GetBlogs
{
    public class Handler : IRequestHandler<Query, List<BlogVm>>
    {
        private readonly IBlogRepository _blogRepository;
        private readonly IMapper _mapper;

        public Handler(IBlogRepository blogRepository,IMapper mapper)
        {
            _blogRepository = blogRepository;
            _mapper = mapper;
        }
        public async Task<List<BlogVm>> Handle(Query request, CancellationToken cancellationToken)
        {
           var blogs= await _blogRepository.GetAllBlogsAsync();
           //var blogList = blogs.Select(x => new BlogVm
           // {
           //     Id = x.Id,
           //     Name = x.Name,
           //     Description = x.Description,
           //     Author = x.Author,
           // }).ToList();
           var blogList =_mapper.Map<List<BlogVm>>(blogs);
            return blogList;

        }
    }
}
