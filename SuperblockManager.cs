using System;

public class SuperblockManager
{
    private readonly VirtualDisk _disk;

    public SuperblockManager(VirtualDisk disk)
    {
        _disk = disk ?? throw new ArgumentNullException(nameof(disk));
    }

    
    public byte[] ReadSuperblock()
    {
        return _disk.ReadCluster(FsConstants.SUPERBLOCK_CLUSTER);
    }

    public void WriteSuperblock(byte[] data)
    {
        if (data == null) throw new ArgumentNullException(nameof(data));
        if (data.Length != FsConstants.CLUSTER_SIZE)
            throw new ArgumentException($"Superblock must be exactly {FsConstants.CLUSTER_SIZE} bytes.");

        _disk.WriteCluster(FsConstants.SUPERBLOCK_CLUSTER, data);
    }
}