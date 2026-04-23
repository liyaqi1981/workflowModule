using System;
using System.Runtime.InteropServices;

namespace OpenCodeDemo.Native;

public static class CvOledWrapper
{
    private const string DllName = "cvOled.dll";

    public enum CVOLED_ERROR
    {
        CVLED_SUCCESS = 0,
        CVLED_PARAM_E,
        CVLED_INPUT_E,
        CVLED_SCRREN_NOT_SUPPORT,
        CVLED_INIT_E,
        SAVE_E,
        OUT_OF_BOUNDRY,
        ALGORITHM_E,
        MORIE_E,
        PARTICLE_E,
        EXT_LIGHT_E,
        FOCUS_E,
        AAROT_E,
        PERPENDICULAR_E,
        PATTERN_E,
        DONGLE_E,
        BLACKSCREEN_E,
        VH_LINE_E,
        CONSISTANT_STAIN_E,
        MURA_E,
        PARTICLE_WARN,
        POSITION_QUALITY_E,
        CVLED_BUILD_E
    }

    public enum CVOLED_COLOR
    {
        BLUE = 0,
        GREEN = 1,
        RED = 2,
        WHITE = 3
    }

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern void CvOledInit();

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern void CvOledInitWithLogPath([MarshalAs(UnmanagedType.LPStr)] string log_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern void CvOledRealse();

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern IntPtr CvOledProcessCreate([MarshalAs(UnmanagedType.LPStr)] string json);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern bool cvOledProcessRelease(IntPtr handle);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR CvOledLoadParam(IntPtr handle, [MarshalAs(UnmanagedType.LPStr)] string json);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern CVOLED_ERROR CvfindDotsArray(IntPtr handle, uint w, uint h, IntPtr imgdata, int type, CVOLED_COLOR color);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern CVOLED_ERROR CvRebuildPixels(IntPtr handle, uint w, uint h, IntPtr imgdata, ref uint w_rebuilt, ref uint h_rebuilt, IntPtr rebuiltdata, int type, CVOLED_COLOR color, float exp, [MarshalAs(UnmanagedType.LPStr)] string des_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern CVOLED_ERROR CvfindParticles(IntPtr handle, uint w, uint h, IntPtr imgdata, int type, CVOLED_COLOR color);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern CVOLED_ERROR CvfillParticles(IntPtr handle, uint w, uint h, IntPtr imgdata, IntPtr resultdata, int type, int fill_mode, CVOLED_COLOR color, [MarshalAs(UnmanagedType.LPStr)] string path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern CVOLED_ERROR CvMorieFilter(IntPtr handle, uint w, uint h, IntPtr imgdata, IntPtr resultdata, int type, [MarshalAs(UnmanagedType.LPStr)] string des_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern float plateFormAdjust(IntPtr handle, int imageWidth, int imageHeight, IntPtr data, int imgType, int threshold, int ContourFilter, float maxDiff, float degreeLimit, bool saveImage);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern void calPerpendicularity(IntPtr handle, int width, int height, IntPtr data, int img_type, bool need_repositioning, ref double diff_width, ref double diff_height, IntPtr fourPointsXY);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR inspectOneSampleAbnormalPanel(int cameraIdx, int colorType, int grayLevel, IntPtr imgdata, int camWidth, int camHeight, int dataTypeIn, [MarshalAs(UnmanagedType.LPStr)] string outDir);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern double Articulation(IntPtr handle, IntPtr dataIn, int width, int height, int imgType);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern int GetAverageGray(IntPtr handle, IntPtr data, int inputWidth, int inputHeight, int imgType, int startW, int startH, int validWidth, int validHeight);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern bool saveImageGray(IntPtr handle, IntPtr data, int width, int height, [MarshalAs(UnmanagedType.LPStr)] string filename);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern bool isExtLitsAccendentlyON(IntPtr handle, IntPtr data, int inputWidth, int inputHeight, int imgType);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern bool imgConvertU16toU8(IntPtr handle, IntPtr data16, IntPtr data8, ulong n_pixels, double scale);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern bool imgGetRoiImage(IntPtr handle, IntPtr data, int inputWidth, int inputHeight, int imgType, IntPtr rstData, int startW, int startH, int validWidth, int validHeight);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern ulong loadPictureMemLength([MarshalAs(UnmanagedType.LPStr)] string path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern int loadPicture([MarshalAs(UnmanagedType.LPStr)] string path, ref uint w, ref uint h, ref uint type, IntPtr imgdata);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern void CvTest();

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern CVOLED_ERROR CvGetMinAreaQuard(IntPtr handle, uint w, uint h, IntPtr imgdata, int type, CVOLED_COLOR color, IntPtr X, IntPtr Y);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern CVOLED_ERROR B7ConsistantStainMonitoring(IntPtr handle, uint w, uint h, IntPtr imgdata, int type);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern void B7ConsistantStainMonitoringInitialize(IntPtr handle);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern CVOLED_ERROR CvfindParticlesSelfCheck(IntPtr handle, uint w, uint h, IntPtr imgdata, int type, CVOLED_COLOR color);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern CVOLED_ERROR CvfillParticlesSelfCheck(IntPtr handle, uint w, uint h, IntPtr imgdata, IntPtr resultdata, int type, CVOLED_COLOR color, [MarshalAs(UnmanagedType.LPStr)] string path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern CVOLED_ERROR normalizeConvert2intB7(uint w, uint h, IntPtr imgdata, IntPtr resultdata, int ref_base, int type, [MarshalAs(UnmanagedType.LPStr)] string path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern CVOLED_ERROR getMinAreaQuardMemImp(uint w, uint h, IntPtr imgdata, int type, CVOLED_COLOR color, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, IntPtr x, IntPtr y);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR getMinAreaQuardImp([MarshalAs(UnmanagedType.LPStr)] string img_path, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, IntPtr x, IntPtr y);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern CVOLED_ERROR CvRotate(IntPtr handle, uint w, uint h, IntPtr imgdata, IntPtr resultdata, int type, [MarshalAs(UnmanagedType.LPStr)] string des_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern CVOLED_ERROR CvCheckExtLight(IntPtr handle, uint w, uint h, int type, IntPtr imgdata);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern CVOLED_ERROR CvNormalizeArcEdges(IntPtr handle, uint w, uint h, IntPtr imgdata, IntPtr resultdata, int type, CVOLED_COLOR color, [MarshalAs(UnmanagedType.LPStr)] string des_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern CVOLED_ERROR CvFancyEdges(IntPtr handle, uint w, uint h, IntPtr imgdata, IntPtr resultdata, int type, CVOLED_COLOR color, [MarshalAs(UnmanagedType.LPStr)] string des_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern CVOLED_ERROR CvInterRB(IntPtr handle, uint w, uint h, IntPtr imgdata, IntPtr resultdata, int type, CVOLED_COLOR color, int direction, [MarshalAs(UnmanagedType.LPStr)] string des_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern CVOLED_ERROR CvRebuildPixelsWithOutPostProc(IntPtr handle, uint w, uint h, IntPtr imgdata, ref uint w_rebuilt, ref uint h_rebuilt, IntPtr rebuiltdata, int type, CVOLED_COLOR color, float exp, [MarshalAs(UnmanagedType.LPStr)] string des_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern void generatSimulationPic([MarshalAs(UnmanagedType.LPStr)] string root_path, int pic_num, int type, [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPStr)] string[] files_tif, float[] exps, int[] gray_levels, float g_min, float g_max, float gamma, float minLv);



    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findDotsArrayImp([MarshalAs(UnmanagedType.LPStr)] string img_path, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string position_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findDotsArrayMemImp(uint w, uint h, IntPtr imgdata, int type, CVOLED_COLOR color, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string position_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findDotsArrayMemReturnMemImp(uint w, uint h, IntPtr imgdata, int type, CVOLED_COLOR color, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, ref int col, ref int row, ref float x_interval, ref float y_interval, ref float angle, IntPtr pX, IntPtr pY);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findDotsArrayMemReturnMemWithPositionImgImp(uint w, uint h, IntPtr imgdata, int type, CVOLED_COLOR color, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string input_json, ref int col, ref int row, ref float x_interval, ref float y_interval, ref float angle, IntPtr pX, IntPtr pY);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findDotsArrayThreeChannelsMemImp(uint w, uint h, IntPtr imgdata, int type, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string position_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR rebuildPixelsImp([MarshalAs(UnmanagedType.LPStr)] string img_path, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string position_path, [MarshalAs(UnmanagedType.LPStr)] string result_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR rebuildPixelsMemImp(uint w, uint h, IntPtr imgdata, int type, CVOLED_COLOR color, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string position_path, ref uint res_w, ref uint res_h, IntPtr resdata);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR rebuildPixelsThreeChannelsMemImp(uint w, uint h, IntPtr imgdata, int type, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string position_path, ref uint resX_w, ref uint resX_h, IntPtr resdataX, ref uint resY_w, ref uint resY_h, IntPtr resdataY, ref uint resZ_w, ref uint resZ_h, IntPtr resdataZ);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR rebuildPixelsWithRadiusMemImp(uint w, uint h, IntPtr imgdata, int type, CVOLED_COLOR color, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, float radius_factor, [MarshalAs(UnmanagedType.LPStr)] string position_path, ref uint res_w, ref uint res_h, IntPtr resdata);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR rebuildPixelsByAAMemImp(uint w, uint h, IntPtr imgdata, int type, CVOLED_COLOR color, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, ref uint res_w, ref uint res_h, IntPtr resdata);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR rebuildPixelsPosMemReturnMemImp(uint w, uint h, IntPtr imgdata, int type, CVOLED_COLOR color, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, int col, int row, float x_interval, float y_interval, float angle, IntPtr pX, IntPtr pY, ref uint res_w, ref uint res_h, IntPtr resdata);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR rebuildPixelsWithRadiusFactorPosMemReturnMemImp(uint w, uint h, IntPtr imgdata, int type, CVOLED_COLOR color, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, float radius_factor, int col, int row, float x_interval, float y_interval, float angle, IntPtr pX, IntPtr pY, ref uint res_w, ref uint res_h, IntPtr resdata);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR rebuildPixelsForCvcieImp([MarshalAs(UnmanagedType.LPStr)] string img_path, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string position_path, [MarshalAs(UnmanagedType.LPStr)] string result_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR combineSpacingDataImp([MarshalAs(UnmanagedType.LPStr)] string img_path_list, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string result_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR combineSpacingDataMemImp(uint w, uint h, IntPtr imgdata, int type, ulong len, int n_pics, int spacing_x, int spacing_y, ref uint w_comb, ref uint h_comb, IntPtr rst);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR combineQuaterImagesMemImp(uint w, uint h, IntPtr imgdata, int type, ulong len, IntPtr rst);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findPixelDefectsForRebuildPicImp([MarshalAs(UnmanagedType.LPStr)] string img_path, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findPixelDefectsForRebuildPicMemImp(uint w, uint h, IntPtr imgdata, int type, CVOLED_COLOR color, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findPixelDefectsForRebuildPicGradingImp([MarshalAs(UnmanagedType.LPStr)] string img_path, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string path, [MarshalAs(UnmanagedType.LPStr)] string result_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findPixelDefectsForRebuildPicGradingMemImp(uint w, uint h, IntPtr imgdata, int type, CVOLED_COLOR color, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string path, [MarshalAs(UnmanagedType.LPStr)] string result_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findPixelDefectsForRebuildPicGradingMethod2Imp([MarshalAs(UnmanagedType.LPStr)] string img_path, [MarshalAs(UnmanagedType.LPStr)] string sn, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string path, [MarshalAs(UnmanagedType.LPStr)] string result_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findPixelDefectsForRebuildPicGradingMethod2MemImp(uint w, uint h, IntPtr imgdata, int type, [MarshalAs(UnmanagedType.LPStr)] string sn, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string path, [MarshalAs(UnmanagedType.LPStr)] string result_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR detectBrightPixelsForBlackScreenImp([MarshalAs(UnmanagedType.LPStr)] string img_path, [MarshalAs(UnmanagedType.LPStr)] string sn, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string path, [MarshalAs(UnmanagedType.LPStr)] string result_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR detectBrightPixelsForBlackScreenMemImp(uint w, uint h, IntPtr imgdata, int type, [MarshalAs(UnmanagedType.LPStr)] string sn, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string path, [MarshalAs(UnmanagedType.LPStr)] string result_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern int findPixelDefectsForQuardImgMemImp(uint w, uint h, IntPtr imgdata, int type, float th, int num_th, int index, [MarshalAs(UnmanagedType.LPStr)] string predix_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern int findPixelDefectsForQuardImgMemWithConfigImp(uint w, uint h, IntPtr imgdata, int type, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string predix_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findParticlesForRebuildPicImp([MarshalAs(UnmanagedType.LPStr)] string img_path, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string mask_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findParticlesBlackMemForRebuildPicImp(uint w, uint h, IntPtr imgdata, int type, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string mask_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findParticlesSelfCheckMemForRebuildPicImp(uint w, uint h, IntPtr imgdata, int type, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string mask_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR fillParticlesImp([MarshalAs(UnmanagedType.LPStr)] string img_path, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string mask_path, [MarshalAs(UnmanagedType.LPStr)] string result_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR fillParticlesBlackMemImp(uint w, uint h, IntPtr imgdata, int type, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string mask_path, IntPtr des_data);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR fillParticlesSelfCheckMemImp(uint w, uint h, IntPtr imgdata, int type, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string mask_path, IntPtr des_data);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findMuraImp([MarshalAs(UnmanagedType.LPStr)] string img_path, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string result_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findMuraMemImp(uint w, uint h, IntPtr imgdata, int type, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string result_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findLineImp([MarshalAs(UnmanagedType.LPStr)] string img_path, [MarshalAs(UnmanagedType.LPStr)] string cfg_path, [MarshalAs(UnmanagedType.LPStr)] string result_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findLineMemImp(uint w, uint h, IntPtr imgdata, int type, CVOLED_COLOR color, [MarshalAs(UnmanagedType.LPStr)] string cfg_path, [MarshalAs(UnmanagedType.LPStr)] string result_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findDotsArrayByCornerPtsImp([MarshalAs(UnmanagedType.LPStr)] string img_path, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string position_path, IntPtr pX, IntPtr pY);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findDotsArrayByCornerPtsMemImp(uint w, uint h, IntPtr imgdata, int type, CVOLED_COLOR color, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string position_path, IntPtr pX, IntPtr pY);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findDotsArrayByCornerPtsMemReturnMemImp(uint w, uint h, IntPtr imgdata, int type, CVOLED_COLOR color, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, IntPtr cX, IntPtr cY, ref int col, ref int row, ref float x_interval, ref float y_interval, ref float angle, IntPtr pX, IntPtr pY);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findDotsArrayByCornerPtsMemWithPositionImgImp(uint w, uint h, IntPtr imgdata, int type, CVOLED_COLOR color, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string input_json, IntPtr cX, IntPtr cY, ref int col, ref int row, ref float x_interval, ref float y_interval, ref float angle, IntPtr pX, IntPtr pY);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findVHLineMemImp(uint w, uint h, IntPtr imgdata, int type, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string result_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findVHLine1MemImp(uint w, uint h, IntPtr imgdata, int src_type, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string result_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR AOIDetectALLMemImp(uint w, uint h, IntPtr imgdata, int src_type, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string dynamic_json, [MarshalAs(UnmanagedType.LPStr)] string result_json);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR interpPositionImp([MarshalAs(UnmanagedType.LPStr)] string img_path, [MarshalAs(UnmanagedType.LPStr)] string position_path, [MarshalAs(UnmanagedType.LPStr)] string position_ext_path, int spacing_x, int spacing_y, int whole_w, int whole_h, int skip_col, int skip_row, CVOLED_COLOR color);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR cvRebuildLcdBlockImp([MarshalAs(UnmanagedType.LPStr)] string img_path, [MarshalAs(UnmanagedType.LPStr)] string position_path, [MarshalAs(UnmanagedType.LPStr)] string result_path, CVOLED_COLOR color);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR calDemuraCsv([MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPStr)] string[] img_lists, int img_num, float[] outThs, float[] gray_levels, float[] exp);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern int saveTifFromCsvImf([MarshalAs(UnmanagedType.LPStr)] string csv_path, [MarshalAs(UnmanagedType.LPStr)] string tif_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern int saveCvrawToTif([MarshalAs(UnmanagedType.LPStr)] string cvraw_path, [MarshalAs(UnmanagedType.LPStr)] string tif_path);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern int readCvrawToMem([MarshalAs(UnmanagedType.LPStr)] string cvraw_path, IntPtr data, ref int w, ref int h, ref int type);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern void calVasByFile([MarshalAs(UnmanagedType.LPStr)] string img_path, float exp, float cut_off, ref double v_jnd, ref double h_jnd);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern bool cvGetCaliItemPositionsByFile([MarshalAs(UnmanagedType.LPStr)] string img_path, float th, int min_w, int min_h);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern bool cvGetCaliItemPositions(uint w, uint h, IntPtr imgdata, int src_type, float th, int min_w, int min_h, IntPtr corner_pts_x, IntPtr corner_pts_y, IntPtr num, IntPtr c_x, IntPtr c_y, IntPtr c_num);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
    public static extern CVOLED_ERROR findDotsArrayLowPitchImp([MarshalAs(UnmanagedType.LPStr)] string img_path, [MarshalAs(UnmanagedType.LPStr)] string cfg_json, [MarshalAs(UnmanagedType.LPStr)] string position_path);
}
