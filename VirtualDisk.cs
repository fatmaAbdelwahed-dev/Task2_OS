using System;
using System.IO;

public class VirtualDisk
{
    private const int CLUSTER_SIZE = 1024;
    private const int TOTAL_CLUSTERS = 1024;
    private FileStream diskFile;

    public void Initialize(string path)
    {
        if (!File.Exists(path))
        {
            using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
            {
                byte[] zeroData = new byte[CLUSTER_SIZE];
                for (int i = 0; i < TOTAL_CLUSTERS; i++)
                {
                    fs.Write(zeroData, 0, CLUSTER_SIZE);
                }
            }
        }
        diskFile = new FileStream(path, FileMode.Open, FileAccess.ReadWrite);
    }

    public byte[] ReadCluster(int clusterNumber)
    {
        if (clusterNumber < 0 || clusterNumber >= TOTAL_CLUSTERS)
        {
            throw new ArgumentOutOfRangeException(nameof(clusterNumber), "Cluster number must be between 0 and 1023");
        }
        byte[] data = new byte[CLUSTER_SIZE];
        diskFile.Seek(clusterNumber * CLUSTER_SIZE, SeekOrigin.Begin);
        diskFile.Read(data, 0, CLUSTER_SIZE);
        return data;
    }

    public void WriteCluster(int clusterNumber, byte[] data)
    {
        if (clusterNumber < 0 || clusterNumber >= TOTAL_CLUSTERS)
        {
            throw new ArgumentOutOfRangeException(nameof(clusterNumber), "Cluster number must be between 0 and 1023");
        }
        if (data.Length != CLUSTER_SIZE)
        {
            throw new ArgumentException("Data must be exactly 1024 bytes");
        }
        diskFile.Seek(clusterNumber * CLUSTER_SIZE, SeekOrigin.Begin);
        diskFile.Write(data, 0, CLUSTER_SIZE);
        diskFile.Flush();
    }

    public long GetDiskSize()
    {
        return diskFile.Length;
    }

    public void CloseDisk()
    {
        diskFile.Flush();
        diskFile.Close();
    }
}