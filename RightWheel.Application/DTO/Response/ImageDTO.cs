using System.Text.Json.Serialization;

namespace RightWheel.Application.DTO.Response
{
    public class ImageDTO
    {
        public long Id { get; set; }

        [JsonIgnore]
        public string ObjectKey { get; set; } = "";

        public string Url { get; set; } = "";
    }
}
