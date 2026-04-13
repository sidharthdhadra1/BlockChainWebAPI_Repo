using System;

namespace Application.DTOs
{
    public class BlockchainDto
    {
        public string Chain { get; set; }
        public string RawData { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
