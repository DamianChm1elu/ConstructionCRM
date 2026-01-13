namespace ConstructionCRM.Models
{
    public class MessageItem
    {
        public string Sender { get; set; }
        public string Subject { get; set; }
        public string Date { get; set; }
        public string Preview { get; set; }

        public override string ToString() => $"{Sender}: {Subject}";
    }
}
