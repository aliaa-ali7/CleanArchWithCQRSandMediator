using AutoMapper;
using CleanArchWithCQRSandMediator.Domain.Entity;
using CleanArchWithCQRSandMediator.Domain.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchWithCQRSandMediator.Application.Blogs.Commands.UpdateBlog
{
    internal class Handler : IRequestHandler<CommandUpdate, int>
    {
        private readonly IBlogRepository _blogRepository;
        private readonly IMapper _mapper;

        public Handler(IBlogRepository blogRepository,IMapper mapper)
        {
            _blogRepository = blogRepository;
            _mapper = mapper;

        }
        public async Task<int> Handle(CommandUpdate request, CancellationToken cancellationToken)
        {
            var entity = new Blog()
            {
                Id = request.Id,
                Name = request.Name,
                Description = request.Description,
                Author = request.Author,
            };
            return await _blogRepository.UpdateAsync(request.Id, entity);
        }
    }
}
