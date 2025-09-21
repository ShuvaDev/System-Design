using Merkle_Proof_CLI;
using System.Text.Json;

public class Program
{
    // dotnet run -- -d D:\System-Design\Merkle-Proof-CLI\Files -v D:\System-Design\Merkle-Proof-CLI\Files\InputFile1.txt -p

    public static void Main(string[] args)
    {
        var dataBlocks = new List<string>();
        string inputFile = null;
        string directory = null;
        string outputFile = null;
        string verifyTarget = null;
        bool pretty = false;
        bool isFilePaths = false;

        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "-i": case "--input-file": inputFile = args[++i]; break;
                case "-d": case "--directory": directory = args[++i]; break;
                case "-o": case "--output-file": outputFile = args[++i]; break;
                case "-p": case "--pretty": pretty = true; break;
                case "-v": case "--verify": verifyTarget = args[++i]; break;
                default: dataBlocks.Add(args[i]); break;
            }
        }

        // Handle directory
        if (directory != null)
        {
            dataBlocks = FileUtils.GetFilesInDirectory(directory);
            isFilePaths = true;
        }

        // Handle input file
        if (inputFile != null)
        {
            var fileBlocks = FileUtils.ReadDataBlocks(inputFile);
            dataBlocks.AddRange(fileBlocks);
        }

        if (dataBlocks.Count == 0)
        {
            Console.Error.WriteLine("No data blocks or files provided.");
            return;
        }

        var tree = new MerkleTree();
        tree.Build(dataBlocks, isFilePaths);

        if (tree.Root == null)
        {
            Console.Error.WriteLine("Failed to build Merkle Tree.");
            return;
        }

        // Output tree
        if (outputFile != null)
        {
            FileUtils.WriteOutputFile(outputFile, tree.Root, pretty);
            Console.WriteLine($"Merkle Tree saved to {outputFile}");
        }
        else
        {
            var jsonOptions = new JsonSerializerOptions { WriteIndented = pretty };
            Console.WriteLine("Merkle Tree:");
            Console.WriteLine(JsonSerializer.Serialize(tree.Root, jsonOptions));
        }

        Console.WriteLine($"\nMerkle Root: {tree.Root.Hash}");
        
        // Handle verification
        if (verifyTarget != null)
        {
            var proof = MerkleProofs.GenerateProof(verifyTarget, dataBlocks, tree.Levels, isFilePaths);
            
            if (proof == null)
            {
                Console.WriteLine($"Verification failed: '{verifyTarget}' not found in tree.");
            }
            else
            {
                bool isValid = MerkleProofs.VerifyProof(verifyTarget, proof, tree.Root.Hash, isFilePaths);
                Console.WriteLine($"\nVerification for '{verifyTarget}': {(isValid ? "VALID" : "INVALID")}");
                Console.WriteLine("Merkle Proof:");
                var jsonOptions = new JsonSerializerOptions { WriteIndented = pretty };
                Console.WriteLine(JsonSerializer.Serialize(proof, jsonOptions));
            }
        }

    }
}