namespace origami.Models
{
    public class SubmitWorkRequest
    {
        public string Id { get; set; }
        public string? ReceiptHandle { get; set; }
        public string? RegionName { get; set; }
        public string Base64EncodedThumbnailData { get; set; }
        public string[] DependencyUris { get; set; }
        public long TimeTakenInTicks { get; set; }
        public int ThumbnailType { get; set; }
        public long AssetHashId { get; set; }
        public int ImageFormat { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public bool RequiresDeepModeration { get; set; }
        public long TimeInQueueInMilliseconds { get; set; }
        public string ThumbnailsGenerationStartTime { get; set; }
        public string? MachineName { get; set; }
        public string RelayName { get; set; }
        public int ApproximateReceiveCount { get; set; }
    }
}
