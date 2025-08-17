namespace Domain.Entities
{
    public class Consumer : BaseEntity<int>
    {
        public string Name { get; set; }
        public int Limit { get; set; }
    }
}
