namespace Merkle_Proof_CLI
{
    public class MerkleNode
    {
        public string Hash { get; set; }
        public string Data { get; set; } // Only for leaves
        public string FilePath { get; set; } // Only for file leaves
        public MerkleNode Left { get; set; }
        public MerkleNode Right { get; set; }
    }
}
