namespace VeryPrettie.Common
{
    public class ResponseExecute
    {
        public int id { get; set; }

        public bool success { get; set; }

        public string? message { get; set; }

        public dynamic? data { get; set; }
    }
}
