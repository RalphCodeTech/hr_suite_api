using Persistence;

namespace Application.Files
{
    public class FilesStatus
    {

        private readonly DataContext _context;
        public string Name { get; set; }
        public int MediaTypeId { get; set; }
        public int Size { get; set; }
        public string Url { get; set; }
        public string Path { get; set; }
        public string Thumbnail_url { get; set; }
        public string ThumbnailUrl { get; set; }


        public FilesStatus(FileInfo fileInfo, String fileURL, string thumbnailUrl, DataContext context)
        {
            _context = context;
            SetValues(fileInfo.Name, (int)fileInfo.Length, fileInfo.FullName, fileURL, thumbnailUrl);
        }

        private void SetValues(string fileName, int fileLength, string fullPath, string fileURL, string thumnailUrl)
        {
            Name = fileName;
            ThumbnailUrl = thumnailUrl;
            Size = fileLength;
            Url = fileURL;
            Path = fullPath;
            var ext = System.IO.Path.GetExtension(fullPath);
        }

    }
}
