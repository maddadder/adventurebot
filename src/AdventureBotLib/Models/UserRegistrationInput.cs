using Newtonsoft.Json;

namespace AdventureBot.Models
{
    public class UserRegistrationInput
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }
        
        [JsonProperty("[REDACTED-kv_secret]")]
        public string [REDACTED-kv_secret] { get; set; }  

        [JsonProperty("baseUri")]
        public string BaseUri { get; set; }

        [JsonProperty("instanceId")]
        public string InstanceId { get; set; }
    }
}