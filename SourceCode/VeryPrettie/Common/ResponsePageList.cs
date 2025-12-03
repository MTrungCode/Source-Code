namespace VeryPrettie.Common
{
    public class ResponsePageList : ResponseList
    {
        public int total_page { get; set; }
        public int total_row { get; set; }
        public int current_page { get; set; }
        public int page_size { get; set; }

        public ResponsePageList() {
            this.success = true;
            this.message = "Success";
        }

        public ResponsePageList(bool success, string message) : base(success, message) {
            this.success = success;
            this.message = message;
        }
    }
}
