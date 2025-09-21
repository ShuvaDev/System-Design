namespace Merkle_Proof_CLI
{
    public class ProofStep
    {
        public string Hash { get; set; }
        public string Position { get; set; }
    }

    public class MerkleProofs
    {
        // Generate proof for target item
        public static List<ProofStep> GenerateProof(
            string target, List<string> items, List<List<MerkleNode>> levels, bool isFilePaths = false)
        {
            string targetHash = isFilePaths ? HashUtils.HashFile(target) : HashUtils.HashData(target);

            int index = -1;
            for (int i = 0; i < items.Count; i++)
            {
                string itemHash = isFilePaths ? HashUtils.HashFile(items[i]) : HashUtils.HashData(items[i]);
                if (itemHash == targetHash) { index = i; break; }
            }
            if (index == -1) return null;

            var proof = new List<ProofStep>();
            int currentIndex = index;

            for (int level = 0; level < levels.Count - 1; level++)
            {
                var currentLevel = levels[level];
                bool isRight = currentIndex % 2 == 1;
                int siblingIndex = isRight ? currentIndex - 1 : currentIndex + 1;

                if (siblingIndex < currentLevel.Count)
                {
                    proof.Add(new ProofStep { Hash = currentLevel[siblingIndex].Hash, Position = isRight ? "left" : "right" });
                }
                else
                {
                    proof.Add(new ProofStep { Hash = currentLevel[currentIndex].Hash, Position = isRight ? "left" : "right" });
                }

                currentIndex /= 2;
            }

            return proof;
        }


        // Verify proof
        public static bool VerifyProof(string target, List<ProofStep> proof,
                               string merkleRoot, bool isFilePath = false)
        {
            string currentHash = isFilePath ? HashUtils.HashFile(target) : HashUtils.HashData(target);

            foreach (var step in proof)
            {
                currentHash = step.Position == "left"
                    ? HashUtils.HashData(step.Hash + currentHash)
                    : HashUtils.HashData(currentHash + step.Hash);
            }

            return currentHash == merkleRoot;
        }

    }
}
