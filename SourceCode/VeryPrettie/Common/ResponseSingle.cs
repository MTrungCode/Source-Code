namespace VeryPrettie.Common
{
    public class ResponseSingle
    {
        public bool success { get; set; }
        public string? message { get; set; }
        public dynamic? data { get; set; }

        public ResponseSingle() {
            this.success = true;
            this.message = "Success";
        }

        public ResponseSingle(bool success, string message) {
            this.success = success;
            this.message = message;
        }
    }
}
