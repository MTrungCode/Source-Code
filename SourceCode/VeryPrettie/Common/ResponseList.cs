namespace VeryPrettie.Common
{
    public class ResponseList
    {
        public bool success { get; set; }
        public string? message { get; set; }
        public IEnumerable<dynamic>? data { get; set; }

        public ResponseList() {
            this.success = true;
            this.message = "Success";
        }

        public ResponseList(bool success, string message) {
            this.success = success;
            this.message = message;
        }
    }
}
