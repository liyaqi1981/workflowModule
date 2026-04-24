using System.Runtime.InteropServices;
using OpenCvSharp;

namespace OpenCodeDemo.Services;

public class ImageData
{
    public int Width { get; set; }
    public int Height { get; set; }
    public string Type { get; set; } = string.Empty;
    public int Channels { get; set; }
    public byte[] Data { get; set; } = Array.Empty<byte>();

    public Mat ToMat()
    {
        if (Data == null || Data.Length == 0)
            return new Mat();

        var matType = TypeEnum;
        var mat = new Mat(Height, Width, matType);
        Marshal.Copy(Data, 0, mat.Data, Data.Length);
        return mat;
    }

    private MatType TypeEnum
    {
        get
        {
            if (string.IsNullOrEmpty(Type)) return MatType.CV_8UC3;
            if (Enum.TryParse<MatType>(Type, out var t)) return t;
            return MatType.CV_8UC3;
        }
    }

    public static ImageData FromMat(Mat mat)
    {
        var data = new byte[mat.Total() * mat.ElemSize()];
        Marshal.Copy(mat.Data, data, 0, data.Length);

        return new ImageData
        {
            Width = mat.Width,
            Height = mat.Height,
            Type = mat.Type().ToString(),
            Channels = mat.Channels(),
            Data = data
        };
    }
}