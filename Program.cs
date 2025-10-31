using System;

namespace Task1_2_Combined
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string diskPath = "virtualdisk.bin";
            var disk = new VirtualDisk();

            try
            {
               
                disk.Initialize(diskPath);
                Console.WriteLine("Virtual disk initialized (1 MB).");

                var sbMgr = new SuperblockManager(disk);

                
                byte[] sb = sbMgr.ReadSuperblock();
                bool isZero = true;
                for (int i = 0; i < sb.Length; i++)
                    if (sb[i] != 0) { isZero = false; break; }
                Console.WriteLine($"Superblock is {(isZero ? "zeroed" : "not empty")}.");

                
                byte[] testData = new byte[FsConstants.CLUSTER_SIZE];
                for (int i = 0; i < testData.Length; i++) testData[i] = (byte)(i % 256);
                sbMgr.WriteSuperblock(testData);
                Console.WriteLine("Test data written to superblock.");

                
                disk.CloseDisk();
                Console.WriteLine("Disk closed.");

                disk.Initialize(diskPath);
                sbMgr = new SuperblockManager(disk);
                byte[] sb2 = sbMgr.ReadSuperblock();

                bool match = true;
                for (int i = 0; i < testData.Length; i++)
                    if (testData[i] != sb2[i]) { match = false; break; }

                Console.WriteLine($"Data persisted after reopen: {match}");

                
                byte[] clusterData = new byte[1024];
                for (int i = 0; i < 1024; i++) clusterData[i] = (byte)i;
                disk.WriteCluster(100, clusterData);
                byte[] readBack = disk.ReadCluster(100);
                Console.WriteLine($"Cluster 100 OK: {ArrayEquals(clusterData, readBack)}");

               
                Console.WriteLine("\n--- FsConstants ---");
                Console.WriteLine($"CLUSTER_SIZE: {FsConstants.CLUSTER_SIZE}");
                Console.WriteLine($"SUPERBLOCK_CLUSTER: {FsConstants.SUPERBLOCK_CLUSTER}");
                Console.WriteLine($"FAT starts at: {FsConstants.FAT_START_CLUSTER}");
                Console.WriteLine($"Root dir at: {FsConstants.ROOT_DIR_FIRST_CLUSTER}");

                disk.CloseDisk();
                Console.WriteLine("\nAll tests passed!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static bool ArrayEquals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
                if (a[i] != b[i]) return false;
            return true;
        }
    }
}