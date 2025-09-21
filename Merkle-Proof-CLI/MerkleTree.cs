namespace Merkle_Proof_CLI
{
    public class MerkleTree
    {
        public MerkleNode Root { get; private set; }
        public List<List<MerkleNode>> Levels { get; private set; } = new();

        public void Build(List<string> items, bool isFilePaths = false)
        {
            if (items == null || items.Count == 0)
            {
                Root = null;
                return;
            }

            // Create leaves
            var nodes = new List<MerkleNode>();
            foreach (var item in items)
            {
                string hash = isFilePaths ? HashUtils.HashFile(item) : HashUtils.HashData(item);
                nodes.Add(new MerkleNode
                {
                    Hash = hash,
                    Data = isFilePaths ? null : item,
                    FilePath = isFilePaths ? item : null
                });
            }

            Levels.Clear();
            Levels.Add(nodes);

            // Build tree upwards
            while (nodes.Count > 1)
            {
                var nextLevel = new List<MerkleNode>();
                for (int i = 0; i < nodes.Count; i += 2)
                {
                    if(i + 1 < nodes.Count)
                    {
                        // Case: Pair of nodes
                        var left = nodes[i];
                        var right = nodes[i + 1];

                        // Parent hash = hash(left.hash + right.hash)
                        var combinedHash = HashUtils.HashData(left.Hash + right.Hash);

                        nextLevel.Add(new MerkleNode
                        {
                            Hash = combinedHash,
                            Left = left,
                            Right = right
                        });
                    }
                    else
                    {
                        // Case: Odd number of nodes -> duplicate last one
                        var left = nodes[i];
                        var combinedHash = HashUtils.HashData(left.Hash + left.Hash);

                        nextLevel.Add(new MerkleNode
                        {
                            Hash = combinedHash,
                            Left = left,
                            Right = left
                        });
                    }

                }
                Levels.Add(nextLevel);
                nodes = nextLevel;
            }

            Root = nodes[0];
        }
    }
}
