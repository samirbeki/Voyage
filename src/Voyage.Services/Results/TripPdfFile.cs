namespace Voyage.Services.Results
{
    public class TripPdfFile
    {
        public string FileName { get; set; } = null!;

        public byte[] Content { get; set; } = Array.Empty<byte>();
    }
}
