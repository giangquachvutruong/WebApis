namespace WebApis.Models.Databases
{
    public class FileEntity
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string? OriginalFileName { get; set; }
        public string? FileExtension { get; set; }
        public string? ContentType { get; set; }
        public long FileSize { get; set; }
        public string? StoragePath { get; set; }
        public string? FileUrl { get; set; }
        public string? Checksum { get; set; }
        public bool IsDeleted { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
