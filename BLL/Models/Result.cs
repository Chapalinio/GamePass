namespace BLL.Models
{
    public class Result<T>
    {
        public bool Succeed { get; set; }
        public T? Data { get; set; }
        public List<string> Errors { get; set; } = [];
    }

    public class Result
    {
        public bool Succeed { get; set; }
        public List<string> Errors { get; set; } = [];
    }
}
