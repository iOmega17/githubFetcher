namespace backend.Models
{
    public class Repo2Pdf
    {
        public string RepoUrl { get; set; }
        public string OutputFileName { get; set; }
        public bool KeepRepo { get; set; }
    }
}