namespace Fiorello.ViewModels.Blog
{
    public class BlogVM
    {
        public string Title { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Description { get; set; }
        public string TeacherName { get; set; }
        public BlogImageUIVM BlogImage { get; set; }
    }
}
