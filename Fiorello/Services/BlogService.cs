using Fiorello.Data;
using Fiorello.Models;
using Fiorello.Services.Interfaces;
using Fiorello.ViewModels.Blog;
using Microsoft.EntityFrameworkCore;

namespace Fiorello.Services
{
    public class BlogService : IBlogService
    {
        private readonly AppDbContext _context;
        private readonly IFileService _fileService;

        public BlogService(AppDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        public async Task CreateAsync(BlogCreateVM model)
        {
            List<BlogImage> blogImages = [];
            foreach (var image in model.Photos)
            {
                var fileName = _fileService.GenerateUniqueFileName(image.FileName);
                var path = _fileService.GeneratePath("assets/img", fileName);
                await _fileService.UploadAsync(image, path);

                blogImages.Add(new BlogImage
                {
                    Image = fileName,
                });


            }
            blogImages.FirstOrDefault().IsMain = true;

            Blog blog = new Blog
            {
                Title = model.Title,
                Description = model.Description,
                TeacherName = model.TeacherName,
                BlogImages = blogImages
            };

            await _context.Blogs.AddAsync(blog);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<BlogVM>> GetAllAdminAsync()
        {
            var blogs = await _context.Blogs
                .Select(b => new BlogVM
                {

                    Title = b.Title,
                    Description = b.Description,
                    TeacherName = b.TeacherName,
                    CreatedDate = b.CreatedDate,
                    BlogImage = b.BlogImages
                        .Where(i => i.IsMain)
                        .Select(i => new BlogImageUIVM
                        {
                            Image = i.Image,
                            Ismain = i.IsMain
                        })
                        .FirstOrDefault()
                })
                .ToListAsync();
            return blogs;
        }

        public async Task<IEnumerable<BlogUIVM>> GetAllAsync()
        {
            IEnumerable<BlogUIVM> blogs = await _context.Blogs.
                Include(b => b.BlogImages).
                Select(b => new BlogUIVM
                {
                    Id = b.Id,
                    Title = b.Title,
                    CreatedDate = b.CreatedDate,
                    Description = b.Description,
                    Image = b.BlogImages.FirstOrDefault(i => i.IsMain).Image

                })
                . ToListAsync();
            return blogs;
        }

        public async Task<BlogDetailVM> GetById(int? id)
        {
            var blog = await _context.Blogs
                .Include(b => b.BlogImages)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (blog == null) return null;

            return new BlogDetailVM
            {
                Id = blog.Id,
                Title = blog.Title,
                Description = blog.Description,
                TeacherName = blog.TeacherName,
                CreatedDate = blog.CreatedDate,
                BlogImage = blog.BlogImages.Select(i => new BlogImageUIVM
                {
                    
                    Image = i.Image,
                    Ismain = i.IsMain
                }).ToList()


            }; 

        }
    }
}
