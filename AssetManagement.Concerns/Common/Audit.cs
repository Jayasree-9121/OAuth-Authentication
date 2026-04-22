namespace AssetManagement.Concerns.Common
{
    public class Audit
    {
        public bool IsEnabled { get; set; }

        public DateTime CreatedTimestampUTC { get; set; }

        public DateTime UpdatedTimestampUTC { get; set; }

    }
}
