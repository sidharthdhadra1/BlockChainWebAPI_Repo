using System;

namespace Domain.Entities
{
    public class BlockchainRecord
    {
        public int Id { get; set; }
        public string Chain { get; set; }
        public string RawData { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
