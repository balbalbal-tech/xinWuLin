namespace Jianxia2.BusinessHost;

// Bounded local medicine configuration reads, not atomic hot-reload or path authentication.
internal static class MedicineConfigurationBytes
{
    internal static byte[] Read(string path,int maximumBytes,string lengthError)
    {
        using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        return ReadOpened(stream,maximumBytes,lengthError);
    }
    // Separate stream seam permits deterministic short/growing-input checks without filesystem races.
    internal static byte[] ReadOpened(Stream stream,int maximumBytes,string lengthError)
    {
        if(maximumBytes is <1 or >1048576)throw new ArgumentOutOfRangeException(nameof(maximumBytes));
        long length=stream.Length;
        if(length<1||length>maximumBytes)throw new InvalidDataException(lengthError);
        var bytes=new byte[(int)length];
        try{stream.ReadExactly(bytes);}
        catch(EndOfStreamException e){throw new InvalidDataException(lengthError+"_truncated",e);}
        if(stream.ReadByte()!=-1)throw new InvalidDataException(lengthError+"_grew");
        return bytes;
    }
}
