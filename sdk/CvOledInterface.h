#pragma once
#include "cvOled.h"
#include<string>

//#define EXPORT_CV
#ifdef EXPORT_CV
	#define CV_MYDLL _declspec(dllexport)
	#define CV_EXPORTC extern "C"
	#define CV_STDCALL __stdcall
#else
	#define CV_MYDLL 
	#define CV_EXPORTC 
	#define CV_STDCALL 
#endif
/*
#define CV_MYDLL _declspec(dllexport)
#define CV_EXPORTC extern "C"
#define CV_STDCALL __stdcall
*/
/*
CvOledInterface 
输出用于通用函数调用的接口
*/
/// <summary>
/// Pixel position detection interface
/// </summary>
/// <param name="img_path">Image file path (.tif or .cvraw)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="position_path">Position output file path (.dat or .csv)</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findDotsArrayImp(const char* img_path,const char *cfg_json,const char* position_path);
/// <summary>
/// Pixel position detection interface - memory version
/// </summary>
/// <param name="w">Image width in pixels</param>
/// <param name="h">Image height in pixels</param>
/// <param name="imgdata">Input image data pointer</param>
/// <param name="type">Image type: CV_8UC1(0), CV_16UC1(2), CV_8UC3(16), CV_16UC3(18)</param>
/// <param name="color">Color channel: GREEN(0), RED(1), BLUE(2)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="position_path">Position output file path (.dat or .csv), relative to cropped image coordinates</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findDotsArrayMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, CVOLED_COLOR color, const char* cfg_json, const char* position_path);

/// <summary>
/// Pixel position detection interface - memory version with memory return
/// </summary>
/// <param name="w">Image width in pixels</param>
/// <param name="h">Image height in pixels</param>
/// <param name="imgdata">Input image data pointer</param>
/// <param name="type">Image type: CV_8UC1(0), CV_16UC1(2), CV_8UC3(16), CV_16UC3(18)</param>
/// <param name="color">Color channel: GREEN(0), RED(1), BLUE(2)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="col">LED column count</param>
/// <param name="row">LED row count</param>
/// <param name="x_interval">LED pitch in X direction</param>
/// <param name="y_interval">LED pitch in Y direction</param>
/// <param name="angle">Emission area angle</param>
/// <param name="pX">Output X coordinate array (absolute coordinates), row-major storage, caller must allocate row*col elements</param>
/// <param name="pY">Output Y coordinate array (absolute coordinates), row-major storage, caller must allocate row*col elements</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findDotsArrayMemReturnMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, CVOLED_COLOR color, const char* cfg_json, int &col,int &row, float &x_interval,float &y_interval,float &angle,double * pX,double *pY);
/// <summary>
/// 像素定位接口,内存形式 返回值内存形式
/// </summary>
/// <param name="w"></param>
/// <param name="h"></param>
/// <param name="imgdata"></param>          输入图像数据指针
/// <param name="type"></param>             输入图像数据的类型 CV_8UC1 0 CV_16UC1 2 CV8UC3 16 CV16UC3 18
/// <param name="color"></param>            输入图像的颜色通道
/// <param name="cfg_json"></param>         配置文件路径(文件名后缀需要为.cfg)或者 json字符串
/// <param name="input_json"></param>       输入参数的json字符串 例子如下： {
//"position_img_path":"E:\\document\\colorvision\\项目\\芯颖\\position_g_20251028.tif"
//							}
/// <param name="col"></param>   灯珠 列数
/// <param name="row"></param>   灯珠 行数
/// <param name="x_interval"></param> 灯珠间距x方向
/// <param name="y_interval"></param> 灯珠间距y方向
/// <param name="angle"></param>    发光区角度
/// <param name="pX"></param>       灯珠坐标X指针 绝对坐标 调用方需分配 row*col 个元素
/// <param name="pY"></param>       灯珠坐标Y指针 绝对坐标 调用方需分配 row*col 个元素
/// <returns></returns>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findDotsArrayMemReturnMemWithPositionImgImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, CVOLED_COLOR color, const char* cfg_json,const char*input_json, int& col, int& row, float& x_interval, float& y_interval, float& angle, double* pX, double* pY);
/// <summary>
/// Three-channel position detection, save coordinates to file
/// </summary>
/// <param name="w">Image width in pixels</param>
/// <param name="h">Image height in pixels</param>
/// <param name="imgdata">Input image data pointer</param>
/// <param name="type">Image type: CV_8UC1(0), CV_16UC1(2), CV_8UC3(16), CV_16UC3(18)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="position_path">Position output file path (.dat or .csv)</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findDotsArrayThreeChannelsMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, const char* cfg_json, const char* position_path);

/// <summary>
/// Pixel rebuild interface - file version
/// </summary>
/// <param name="img_path">Input image file path (.tif or .cvraw)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="position_path">Position coordinate file path (.dat or .csv)</param>
/// <param name="result_path">Result output file path (.cvraw)</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
///     CVOLED_ERROR::SAVE_E: Save failed
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL rebuildPixelsImp(const char* img_path, const char* cfg_json, const char* position_path, const char*result_path);
/// <summary>
/// Pixel rebuild interface - memory version
/// </summary>
/// <param name="w">Input image width in pixels</param>
/// <param name="h">Input image height in pixels</param>
/// <param name="imgdata">Input image data pointer</param>
/// <param name="type">Image type: CV_8UC1(0), CV_16UC1(2), CV_8UC3(16), CV_16UC3(18)</param>
/// <param name="color">Color channel: GREEN(0), RED(1), BLUE(2)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="position_path">Position coordinate file path (.dat or .csv)</param>
/// <param name="res_w">Output image width pointer, cannot be NULL</param>
/// <param name="res_h">Output image height pointer, cannot be NULL</param>
/// <param name="resdata">Output image data buffer pointer (CV_32FC1), cannot be NULL</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
///     CVOLED_ERROR::SAVE_E: Save failed
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL rebuildPixelsMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, CVOLED_COLOR color, const char* cfg_json, const char* position_path, uint32_t *res_w, uint32_t *res_h, uint8_t* resdata);
/// <summary>
/// Three-channel pixel rebuild interface - memory version
/// </summary>
/// <param name="w">Input image width in pixels</param>
/// <param name="h">Input image height in pixels</param>
/// <param name="imgdata">Input image data pointer</param>
/// <param name="type">Image type: CV_8UC1(0), CV_16UC1(2), CV_8UC3(16), CV_16UC3(18)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="position_path">Position coordinate file path (.dat or .csv)</param>
/// <param name="resX_w">Output image X width pointer (R channel), cannot be NULL</param>
/// <param name="resX_h">Output image X height pointer (R channel), cannot be NULL</param>
/// <param name="resdataX">Output image X data buffer (R channel), cannot be NULL</param>
/// <param name="resY_w">Output image Y width pointer (G channel), cannot be NULL</param>
/// <param name="resY_h">Output image Y height pointer (G channel), cannot be NULL</param>
/// <param name="resdataY">Output image Y data buffer (G channel), cannot be NULL</param>
/// <param name="resZ_w">Output image Z width pointer (B channel), cannot be NULL</param>
/// <param name="resZ_h">Output image Z height pointer (B channel), cannot be NULL</param>
/// <param name="resdataZ">Output image Z data buffer (B channel), cannot be NULL</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
///     CVOLED_ERROR::SAVE_E: Save failed
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL rebuildPixelsThreeChannelsMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, const char* cfg_json, const char* position_path, uint32_t* resX_w, uint32_t* resX_h, uint8_t* resdataX, uint32_t* resY_w, uint32_t* resY_h, uint8_t* resdataY
	                                                                       , uint32_t* resZ_w, uint32_t* resZ_h, uint8_t* resdataZ);

/// <summary>
/// Pixel rebuild interface with radius factor - memory version
/// </summary>
/// <param name="w">Input image width (pixels)</param>
/// <param name="h">Input image height (pixels)</param>
/// <param name="imgdata">Input image data pointer, cannot be NULL</param>
/// <param name="type">Input image type, supports: CV_8UC1(0), CV_16UC1(2), CV_8UC3(16), CV_16UC3(18)</param>
/// <param name="color">Color channel selection: GREEN(0), RED(1), BLUE(2)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string, cannot be NULL</param>
/// <param name="radius_factor">Radius factor for rebuild. Luminance region radius = radius_factor * LED pitch</param>
/// <param name="position_path">Position coordinate file path (.dat/.csv), cannot be NULL</param>
/// <param name="res_w">Output image width pointer, cannot be NULL</param>
/// <param name="res_h">Output image height pointer, cannot be NULL</param>
/// <param name="resdata">
///     Output image data buffer pointer, cannot be NULL
///     Buffer size requirement: resdata_buf_size >= res_w * res_h * elem_size
///     Output image type is CV_32FC1 (4 bytes per pixel)
/// </param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error (NULL pointer or invalid value)
///     CVLED_INPUT_E: Input image invalid
///     CVOLED_ERROR::SAVE_E: Save failed
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL rebuildPixelsWithRadiusMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, CVOLED_COLOR color, const char* cfg_json, float radius_factor,const char* position_path, uint32_t* res_w, uint32_t* res_h, uint8_t* resdata);
/// <summary>
/// 用AA+resize的方式提取数据
/// </summary>
/// //w,h type 输入图像数据的长宽和类型 CV_8UC1 0 CV_16UC1 2 CV8UC3 16 CV16UC3 18
/// <param name="w"></param>
/// <param name="h"></param>
/// <param name="imgdata"></param>
/// <param name="type"></param>
/// <param name="color"></param>
/// <param name="cfg_json"></param>
/// <param name="res_w"></param>
/// <param name="res_h"></param>
/// <param name="resdata"></param>
/// <returns></returns>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL rebuildPixelsByAAMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, CVOLED_COLOR color, const char* cfg_json,  uint32_t* res_w, uint32_t* res_h, uint8_t* resdata);
/// <summary>
/// Pixel rebuild interface with memory position input - memory return version
/// </summary>
/// <param name="w">Input image width in pixels</param>
/// <param name="h">Input image height in pixels</param>
/// <param name="imgdata">Input image data pointer</param>
/// <param name="type">Image type: CV_8UC1(0), CV_16UC1(2), CV_8UC3(16), CV_16UC3(18)</param>
/// <param name="color">Color channel: GREEN(0), RED(1), BLUE(2)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="col">LED column count</param>
/// <param name="row">LED row count</param>
/// <param name="x_interval">LED pitch in X direction</param>
/// <param name="y_interval">LED pitch in Y direction</param>
/// <param name="angle">Emission area angle</param>
/// <param name="pX">LED X coordinate pointer (absolute coordinates), caller must allocate row*col elements</param>
/// <param name="pY">LED Y coordinate pointer (absolute coordinates), caller must allocate row*col elements</param>
/// <param name="res_w">Output image width pointer, cannot be NULL</param>
/// <param name="res_h">Output image height pointer, cannot be NULL</param>
/// <param name="resdata">Output image data buffer pointer (CV_32FC1), cannot be NULL</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
///     CVOLED_ERROR::SAVE_E: Save failed
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL rebuildPixelsPosMemReturnMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, CVOLED_COLOR color, const char* cfg_json, int col, int row, float x_interval, float y_interval, float angle, double* pX, double* pY, uint32_t* res_w, uint32_t* res_h, uint8_t* resdata);
/// <summary>
/// Pixel rebuild interface with radius factor and memory position input - memory return version
/// </summary>
/// <param name="w">Input image width in pixels</param>
/// <param name="h">Input image height in pixels</param>
/// <param name="imgdata">Input image data pointer</param>
/// <param name="type">Image type: CV_8UC1(0), CV_16UC1(2), CV_8UC3(16), CV_16UC3(18)</param>
/// <param name="color">Color channel: GREEN(0), RED(1), BLUE(2)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="radius_factor">Radius factor: luminance region radius = radius_factor * LED pitch</param>
/// <param name="col">LED column count</param>
/// <param name="row">LED row count</param>
/// <param name="x_interval">LED pitch in X direction</param>
/// <param name="y_interval">LED pitch in Y direction</param>
/// <param name="angle">Emission area angle</param>
/// <param name="pX">LED X coordinate pointer (absolute coordinates), caller must allocate row*col elements</param>
/// <param name="pY">LED Y coordinate pointer (absolute coordinates), caller must allocate row*col elements</param>
/// <param name="res_w">Output image width pointer, cannot be NULL</param>
/// <param name="res_h">Output image height pointer, cannot be NULL</param>
/// <param name="resdata">Output image data buffer pointer (CV_32FC1), cannot be NULL</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
///     CVOLED_ERROR::SAVE_E: Save failed
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL rebuildPixelsWithRadiusFactorPosMemReturnMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, CVOLED_COLOR color, const char* cfg_json,float radius_factor, int col, int row, float x_interval, float y_interval, float angle, double* pX, double* pY, uint32_t* res_w, uint32_t* res_h, uint8_t* resdata);
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL rebuildPixelsForCvcieImp(const char* img_path, const char* cfg_json, const char* position_path, const char* result_path);
/// <summary>
/// Combine spacing data from multiple images - file version
/// </summary>
/// <param name="img_path_list">JSON string containing array of image paths, default order: top-to-bottom rows, left-to-right columns
/// Example: {"paths":["t0.tif","t1.tif","t2.tif","t3.tif"]}</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="result_path">Result output file path (.cvraw)</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
///     CVOLED_ERROR::SAVE_E: Save failed
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL combineSpacingDataImp(const char* img_path_list, const char*cfg_json, const char* result_path);
/// <summary>
/// Combine spacing data from multiple images - memory version
/// </summary>
/// <param name="w">Single image width in pixels</param>
/// <param name="h">Single image height in pixels</param>
/// <param name="imgdata">Input image data pointer</param>
/// <param name="type">Image type: CV_8UC1(0), CV_16UC1(2), CV_32FC1(5)</param>
/// <param name="len">Byte length of each image</param>
/// <param name="n_pics">Total number of images</param>
/// <param name="spacing_x">Number of spacing intervals in X direction</param>
/// <param name="spacing_y">Number of spacing intervals in Y direction</param>
/// <param name="w_comb">Combined image width pointer, cannot be NULL</param>
/// <param name="h_comb">Combined image height pointer, cannot be NULL</param>
/// <param name="rst">Combined output data pointer, caller must allocate sufficient memory</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL combineSpacingDataMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, uint64_t len, int n_pics, int spacing_x, int spacing_y, uint32_t* w_comb, uint32_t* h_comb, uint8_t* rst);
/// <summary>
/// 把4张间隔点亮的数据拼一起,合并后的数据大小与1张相同 p00，p01, p10, p11，
/// </summary>
/// //w,h type 输入图像数据的长宽和类型 CV_8UC1 0 CV_16UC1 2 CV_32FC1 5 CV_8UC3 16 CV_16UC3 18 CV_32FC3 21
/// <param name="w"></param>
/// <param name="h"></param>
/// <param name="imgdata"></param>
/// <param name="type"></param>
/// <param name="len"></param> 所有数据长度
/// <param name="rst"></param> 返回的数据指针
/// <returns></returns>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL combineQuaterImagesMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, uint64_t len, uint8_t* rst);
/// <summary>
/// Find pixel defects in rebuilt image - file version
/// </summary>
/// <param name="img_path">Input image file path (.tif or .cvraw)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="path">Result file path prefix
///     path + "_PDmask_bright.tif": Bright defect mask
///     path + "_PDmask_dark.tif": Dark defect mask
///     path + "_pixel_defects_bright.csv": Bright defect data
///     path + "_pixel_defects_dark.csv": Dark defect data</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findPixelDefectsForRebuildPicImp(const char* img_path, const char* cfg_json, const char* path);
/// <summary>
/// Find pixel defects in rebuilt image - memory version
/// </summary>
/// <param name="w">Image width in pixels</param>
/// <param name="h">Image height in pixels</param>
/// <param name="imgdata">Input image data pointer</param>
/// <param name="type">Image type: CV_8UC1(0), CV_16UC1(2), CV_8UC3(16), CV_16UC3(18)</param>
/// <param name="color">Color channel: GREEN(0), RED(1), BLUE(2)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="path">Result file path prefix</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findPixelDefectsForRebuildPicMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, CVOLED_COLOR color, const char* cfg_json, const char* path);
/// <summary>
/// Find pixel defects in rebuilt image with grading - file version
/// </summary>
/// <param name="img_path">Input image file path (.tif or .cvraw)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="path">Result file path prefix</param>
/// <param name="result_path">Result JSON file path
///     Content: {"GradeLevel": "WELL", "TimeStamp": "_20251107_125326"}</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findPixelDefectsForRebuildPicGradingImp(const char* img_path, const char* cfg_json, const char* path, const char* result_path);
/// <summary>
/// Find pixel defects in rebuilt image with grading - memory version
/// </summary>
/// <param name="w">Image width in pixels</param>
/// <param name="h">Image height in pixels</param>
/// <param name="imgdata">Input image data pointer</param>
/// <param name="type">Image type: CV_8UC1(0), CV_16UC1(2), CV_8UC3(16), CV_16UC3(18)</param>
/// <param name="color">Color channel: GREEN(0), RED(1), BLUE(2)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="path">Result file path prefix</param>
/// <param name="result_path">Result JSON file path</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findPixelDefectsForRebuildPicGradingMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, CVOLED_COLOR color, const char* cfg_json, const char* path,const char *result_path);
/// <summary>
/// 另一种AOI坏点检测方法
/// </summary>
/// <param name="img_path"></param>
/// <param name="sn"></param>    序列号
/// <param name="cfg_json"></param> 参数的json字符串或者文件名
/// <param name="path"></param>  结果文件路径前缀
/// <param name="result_path"></param> 结果json文件路径
/// {
//"GradeLevel": "WELL",
//"TimeStamp" : "20251107_125326"
//}
/// <returns></returns>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findPixelDefectsForRebuildPicGradingMethod2Imp(const char* img_path,const char*sn, const char* cfg_json, const char* path, const char* result_path);
/// <summary>
/// Alternative AOI defect detection method - memory version
/// </summary>
/// <param name="w">Image width in pixels</param>
/// <param name="h">Image height in pixels</param>
/// <param name="imgdata">Input image data pointer</param>
/// <param name="type">Image type: CV_8UC1(0), CV_16UC1(2), CV_8UC3(16), CV_16UC3(18)</param>
/// <param name="sn">Serial number</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="path">Result file path prefix</param>
/// <param name="result_path">Result JSON file path
///     Content: {"MaxDefectDensity": 20.11, "GradeLevel": "WELL", "TimeStamp": "20251107_125326"}</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findPixelDefectsForRebuildPicGradingMethod2MemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, const char* sn, const char* cfg_json, const char* path, const char* result_path);
/// <summary>
/// 黑画面检测
/// </summary>
/// <param name="img_path"></param>
/// <param name="sn"></param> 序列号
/// <param name="cfg_json"></param> 参数的json字符串或者文件名
/// <param name="path"></param>结果文件路径前缀
/// <param name="result_path"></param>   //亮点个数和时间戳
/// /// {
/////"GradeLevel": "WELL",
//"BrightCount": 93,
//"TimeStamp" : "20251107_125326"
//}
/// <returns></returns>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL detectBrightPixelsForBlackScreenImp(const char* img_path,const char*sn, const char* cfg_json, const char* path, const char* result_path);
/// <summary>
/// 黑画面检测
/// </summary>
/// <param name="w"></param>
/// <param name="h"></param>
/// <param name="imgdata"></param>
/// <param name="type"></param>
/// <param name="sn"></param> 序列号
/// <param name="cfg_json"></param>
/// <param name="path"></param>  
/// <param name="result_path"></param>结果json文件路径
/// /// /// {
/// //"GradeLevel": "WELL",
//"BrightCount": 93,                 //亮点个数和时间戳
//"TimeStamp" : "20251107_125326"
//}

/// <returns></returns>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL detectBrightPixelsForBlackScreenMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, const char* sn, const char* cfg_json, const char* path, const char* result_path);
/// <summary>
/// Quarter image bright pixel detection
/// </summary>
/// <param name="w">Image width in pixels</param>
/// <param name="h">Image height in pixels</param>
/// <param name="imgdata">Input image data pointer</param>
/// <param name="type">Image type: CV_8UC1(0), CV_16UC1(2), CV_8UC3(16), CV_16UC3(18)</param>
/// <param name="th">Brightness threshold</param>
/// <param name="num_th">Defective LED threshold</param>
/// <param name="index">Quarter image position index:
///     0 1
///     2 3</param>
/// <param name="predix_path">Result file path prefix</param>
/// <returns>
///     1: Normal
///     -1: NG
///     -2: Other error
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL int CV_STDCALL findPixelDefectsForQuardImgMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type,float th,int num_th,int index, const char* predix_path);
/// <summary>
/// 1/4点亮图的亮点检测
/// </summary>
/// <param name="w"></param>
/// <param name="h"></param>
/// <param name="imgdata"></param>
/// <param name="type"></param>  输入图像数据的类型 CV_8UC1 0 CV_16UC1 2 CV8UC3 16 CV16UC3 18
/// <param name="cfg_json"></param>参数的json字符串 
		/* {
		"th" :0.1,
		"num_th" : 10,
		"index" : 1
		}*/
/// <param name="predix_path"></param>保存结果的前缀
/// <returns></returns> 1 正常  -1 NG -2 其他错误
CV_EXPORTC CV_MYDLL int CV_STDCALL findPixelDefectsForQuardImgMemWithConfigImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, const char* cfg_json, const char* predix_path);
/// <summary>
/// Particle detection on rebuilt image - file version
/// </summary>
/// <param name="img_path">Input image file path (.tif or .cvraw)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="mask_path">Particle detection result output path (.cvraw or .tif, CV_8UC1)</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findParticlesForRebuildPicImp(const char* img_path, const char* cfg_json, const char* mask_path);
/// <summary>
/// Particle detection with external light source - memory version
/// </summary>
/// <param name="w">Image width in pixels</param>
/// <param name="h">Image height in pixels</param>
/// <param name="imgdata">Input image data pointer</param>
/// <param name="type">Image type: CV_8UC1(0), CV_16UC1(2), CV_8UC3(16), CV_16UC3(18)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="mask_path">Particle detection result output path (.cvraw or .tif, CV_8UC1)</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findParticlesBlackMemForRebuildPicImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, const char* cfg_json, const char* mask_path);
/// <summary>
/// Self-check particle detection without external light source - memory version
/// </summary>
/// <param name="w">Image width in pixels</param>
/// <param name="h">Image height in pixels</param>
/// <param name="imgdata">Input image data pointer, buffer size must match width, height and type parameters</param>
/// <param name="type">Image type (single channel only): CV_8UC1(0), CV_16UC1(2)</param>
/// <param name="cfg_json">Config JSON string</param>
/// <param name="mask_path">Output mask file path for particle filling input (.cvraw or .tif)</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findParticlesSelfCheckMemForRebuildPicImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, const char* cfg_json, const char* mask_path);

/// <summary>
/// Fill particles (dust) in rebuilt image - file version
/// </summary>
/// <param name="img_path">Input image file path (.tif or .cvraw)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="mask_path">Particle mask file path (.cvraw or .tif)</param>
/// <param name="result_path">Result output file path (.cvraw)</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
///     CVOLED_ERROR::SAVE_E: Save failed
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL fillParticlesImp(const char* img_path, const char* cfg_json, const char* mask_path,const char* result_path);
/// <summary>
/// Fill particles with external light source - memory version
/// </summary>
/// <param name="w">Image width in pixels</param>
/// <param name="h">Image height in pixels</param>
/// <param name="imgdata">Input image data pointer</param>
/// <param name="type">Image type: CV_8UC1(0), CV_16UC1(2), CV_8UC3(16), CV_16UC3(18)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="mask_path">Particle mask file path (.cvraw or .tif)</param>
/// <param name="des_data">Output filled image data pointer</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL fillParticlesBlackMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, const char* cfg_json, const char* mask_path, uint8_t* des_data);
/// <summary>
/// Fill particles without external light source - memory version
/// </summary>
/// <param name="w">Image width in pixels</param>
/// <param name="h">Image height in pixels</param>
/// <param name="imgdata">Input image data pointer</param>
/// <param name="type">Image type: CV_8UC1(0), CV_16UC1(2)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="mask_path">Particle mask file path (.cvraw or .tif)</param>
/// <param name="des_data">Output filled image data pointer</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL fillParticlesSelfCheckMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, const char* cfg_json, const char* mask_path, uint8_t* des_data);
/// <summary>
/// Mura detection interface - file version
/// </summary>
/// <param name="img_path">Input image file path (.tif or .cvraw)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="result_path">Result output file path (.tif or .cvraw)</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
///     CVOLED_ERROR::SAVE_E: Save failed
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findMuraImp(const char* img_path, const char* cfg_json, const char* result_path);
/// <summary>
/// Mura detection interface - memory version
/// </summary>
/// <param name="w">Image width in pixels</param>
/// <param name="h">Image height in pixels</param>
/// <param name="imgdata">Input image data pointer</param>
/// <param name="type">Image type: CV_8UC1(0), CV_16UC1(2), CV_8UC3(16), CV_16UC3(18), CV_32FC1(5) for rebuilt images</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="result_path">Result output file path (.tif or .cvraw)</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
///     CVOLED_ERROR::SAVE_E: Save failed
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findMuraMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type,  const char* cfg_json, const char* result_path);
/// <summary>
/// Line detection interface - file version
/// </summary>
/// <param name="img_path">Input image file path (.tif or .cvraw)</param>
/// <param name="cfg_path">Config file path (.cfg) or JSON string</param>
/// <param name="result_path">Result output file path (.cvraw)</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
///     CVOLED_ERROR::SAVE_E: Save failed
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findLineImp(const char* img_path, const char* cfg_path, const char* result_path);
/// <summary>
/// Line detection interface - memory version
/// </summary>
/// <param name="w">Image width in pixels</param>
/// <param name="h">Image height in pixels</param>
/// <param name="imgdata">Input image data pointer</param>
/// <param name="type">Image type: CV_8UC1(0), CV_16UC1(2), CV_8UC3(16), CV_16UC3(18)</param>
/// <param name="color">Color channel: GREEN(0), RED(1), BLUE(2)</param>
/// <param name="cfg_path">Config file path (.cfg) or JSON string</param>
/// <param name="result_path">Result output file path (.cvraw)</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
///     CVOLED_ERROR::SAVE_E: Save failed
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findLineMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, CVOLED_COLOR color, const char* cfg_path, const char* result_path);

/// <summary>
/// Find outer quadrilateral corner points - file version
/// </summary>
/// <param name="img_path">Input image file path (.tif, .tiff or .cvraw)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="position_path">Position output file path (.dat or .csv)</param>
/// <param name="pX">Output X coordinates of 4 corner points (1 2 order)</param>
/// <param name="pY">Output Y coordinates of 4 corner points (1 2 order)</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findDotsArrayByCornerPtsImp(const char* img_path, const char* cfg_json, const char* position_path, float* pX, float* pY);
/// <summary>
/// Find outer quadrilateral corner points - memory version
/// </summary>
/// <param name="w">Image width in pixels</param>
/// <param name="h">Image height in pixels</param>
/// <param name="imgdata">Input image data pointer</param>
/// <param name="type">Image type: CV_8UC1(0), CV_16UC1(2), CV_8UC3(16), CV_16UC3(18)</param>
/// <param name="color">Color channel: GREEN(0), RED(1), BLUE(2)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="position_path">Position output file path (.dat or .csv), relative to cropped image coordinates</param>
/// <param name="pX">Output X coordinates of 4 corner points (1 2 order)</param>
/// <param name="pY">Output Y coordinates of 4 corner points (1 2 order)</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findDotsArrayByCornerPtsMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, CVOLED_COLOR color, const char* cfg_json, const char* position_path, float* pX, float* pY);

/*
像素定位接口,内存形式 返回值内存形式
//w,h type 输入图像数据的长宽和类型 CV_8UC1 0 CV_16UC1 2 CV8UC3 16 CV16UC3 18
//imgdata 图像数据
cfg_json 配置文件路径(文件名后缀需要为.cfg)或者 json字符串
cX,cY 4个顶点的坐标 ，顺序如下，
1 2
4 3
row,col 灯珠的行列数，
x_interval,y_interval 灯珠行列间距
pX,pY  灯珠的坐标指针，绝对坐标
*/


CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findDotsArrayByCornerPtsMemReturnMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, CVOLED_COLOR color, const char* cfg_json,float* cX, float* cY, int& col, int& row, float& x_interval, float& y_interval, float& angle, double* pX, double* pY);
/// <summary>
/// 像素定位接口,从四个角点开始，内存形式 返回值内存形式
/// </summary>
/// <param name="w"></param>
/// <param name="h"></param>
/// <param name="imgdata"></param> 输入图像
/// <param name="type"></param>
/// <param name="color"></param> 颜色
/// <param name="cfg_json"></param>   配置文件路径(文件名后缀需要为.cfg)或者 json字符串
/// <param name="input_json"></param> 输入参数的json字符串 例子如下： {
//"position_img_path":"E:\\document\\colorvision\\项目\\芯颖\\position_g_20251028.tif"
//							}
/// <param name="cX"></param>cX,cY 4个顶点的坐标 ，顺序如下，
//1 2
//4 3
/// <param name="cY"></param>
/// <param name="col"></param>   row,col 灯珠的行列数，
/// <param name="row"></param>  
/// <param name="x_interval"></param>  灯珠行列间距
/// <param name="y_interval"></param>
/// <param name="angle"></param>
/// <param name="pX"></param>
/// <param name="pY"></param>  灯珠的坐标指针，绝对坐标
/// <returns></returns>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findDotsArrayByCornerPtsMemWithPositionImgImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, CVOLED_COLOR color, const char* cfg_json,const char* input_json, float* cX, float* cY, int& col, int& row, float& x_interval, float& y_interval, float& angle, double* pX, double* pY);
/// <summary>
/// Vertical/Horizontal line detection - memory version
/// </summary>
/// <param name="w">Image width in pixels</param>
/// <param name="h">Image height in pixels</param>
/// <param name="imgdata">Input image data pointer</param>
/// <param name="type">Image type: CV_8UC1(0), CV_16UC1(2), CV_8UC3(16), CV_16UC3(18)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="result_path">Result image output path</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
///     CVOLED_ERROR::SAVE_E: Save failed
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findVHLineMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, const char* cfg_json, const char* result_path);
/// <summary>
/// Vertical/Horizontal line detection (alternative method) - memory version
/// </summary>
/// <param name="w">Image width in pixels</param>
/// <param name="h">Image height in pixels</param>
/// <param name="imgdata">Input image data pointer</param>
/// <param name="src_type">Source image type: CV_8UC1(0), CV_16UC1(2), CV_8UC3(16), CV_16UC3(18)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="result_path">Result image output path</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
///     CVOLED_ERROR::SAVE_E: Save failed
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findVHLine1MemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int src_type, const char* cfg_json, const char* result_path);
/// <summary>
/// aoi检测 包含缺陷点，线和mura
/// </summary>
/// <param name="w"></param>
/// <param name="h"></param>
/// <param name="imgdata"></param>  输入图像
/// <param name="src_type"></param> 图像类型
/// <param name="cfg_json"></param> 配置文件路径(文件名后缀需要为.cfg)或者 json字符串
/// <param name="dynamic_json"></param> 动态输入的 json字符串，例子如下，分辨表示各项测试的使能和结果文件的前缀
 /*
 {"pixel_defect_enable":true,                                                                 
"pixel_path":"E:\\document\\colorvision\\项目\\赛富勒斯\\test\\aoi\\aoi_pixel",
"vh_line_enable" : true,
"vh_line_path" : "E:\\document\\colorvision\\项目\\赛富勒斯\\test\\aoi\\aoi_vh_line",
"mura_enable" : true,
"mura_path" : "E:\\document\\colorvision\\项目\\赛富勒斯\\test\\aoi\\aoi_mura",
}
 */
/// <param name="result_json"></param>结果json路径
/// {
/// 
/*
* 线检测结果文件
"linePath": "E:\\document\\colorvision\\项目\\赛富勒斯\\test\\aoi\\aoi_vh_line__20250826_143511.tif",
//mura检测结果文件
"muraPath" : "E:\\document\\colorvision\\项目\\赛富勒斯\\test\\aoi\\aoi_mura__20250826_143511.tif",
//mura检测结果
"muraResult" : true,
///缺陷点结果文件
"pixelPath" : {
//亮点结果图
        "brightImg": "E:\\document\\colorvision\\项目\\赛富勒斯\\test\\aoi\\aoi_pixel_PDmask_bright_20250826_143511.tif",
		//单点亮点结果汇总
		"brightSingle": "E:\\document\\colorvision\\项目\\赛富勒斯\\test\\aoi\\aoi_pixel_pixel_defect_bright_single_20250826_143511.csv",
		//两连亮点结果汇总
        "brightDouble": "E:\\document\\colorvision\\项目\\赛富勒斯\\test\\aoi\\aoi_pixel_pixel_defect_bright_double_20250826_143511.csv",
		//三连以上亮点汇总
		"brightTrible" : "E:\\document\\colorvision\\项目\\赛富勒斯\\test\\aoi\\aoi_pixel_pixel_defect_bright_triple_and_plus_20250826_143511.csv",
		//两连暗点结果汇总
        "darkDouble" : "E:\\document\\colorvision\\项目\\赛富勒斯\\test\\aoi\\aoi_pixel_pixel_defect_dark_double_20250826_143511.csv",
		//暗点结果图
        "darkImg" : "E:\\document\\colorvision\\项目\\赛富勒斯\\test\\aoi\\aoi_pixel_PDmask_dark_20250826_143511.tif",
		//单点暗点结果汇总
        "darkSingle" : "E:\\document\\colorvision\\项目\\赛富勒斯\\test\\aoi\\aoi_pixel_pixel_defect_dark_single_20250826_143511.csv",
		//三连以上暗点汇总
        "darkTriple" : "E:\\document\\colorvision\\项目\\赛富勒斯\\test\\aoi\\aoi_pixel_pixel_defect_dark_triple_and_plus_20250826_143511.csv",
       //总的结果汇总（等级，坏点数量）
	   "overview" : "E:\\document\\colorvision\\项目\\赛富勒斯\\test\\aoi\\aoi_pixel_AOI_overview_20250826_143511.txt"
},
//缺陷点检测结果
"pixelResult": true,
线检测结果
"vHLineResult" : true
}
*/
/// <returns></returns>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL AOIDetectALLMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int src_type, const char* cfg_json,const char* dynamic_json,const char*result_json);
/*临时测试接口，不需要集成*/
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL interpPositionImp (const char* img_path, const char* position_path, const char* position_ext_path, int spacing_x, int spacing_y, int whole_w, int whole_h, int skip_col, int skip_row, CVOLED_COLOR color);
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL cvRebuildLcdBlockImp(const char* img_path, const char* position_path, const char* result_path, CVOLED_COLOR color);
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL calDemuraCsv(const char** img_lists, int img_num, float* outThs, float* gray_levels, float* exp);
CV_EXPORTC CV_MYDLL int CV_STDCALL saveTifFromCsvImf(std::string csv_path, std::string tif_path);
CV_EXPORTC CV_MYDLL int CV_STDCALL saveCvrawToTif(const char* cvraw_path, const char* tif_path);
CV_EXPORTC CV_MYDLL int CV_STDCALL readCvrawToMem(const char* cvraw_path, uint8_t* data, int& w, int& h, int& type);
CV_EXPORTC CV_MYDLL void CV_STDCALL calVasByFile(const char* img_path,float exp,float cut_off,double& v_jnd, double& h_jnd);

CV_EXPORTC CV_MYDLL BOOL CV_STDCALL cvGetCaliItemPositionsByFile(const char* img_path, float th, int min_w, int min_h);
/*
* 获得校准元素的位置
//w,h type 输入图像数据的长宽和类型 CV_8UC1 0 CV_16UC1 2 CV8UC3 16 CV16UC3 18
//imgdata 图像数据
th  二值化阈值 均值*th  0~1;
min_w,min_h    校准元素的最小宽和高
corner_pts_x, corner_pts_y,  num  角点的坐标 ，每个元素的角点个数
c_x，c_y c_num   校准元素的中心点，校准元素的个数
*/
CV_EXPORTC CV_MYDLL BOOL CV_STDCALL cvGetCaliItemPositions(uint32_t w, uint32_t h, uint8_t* imgdata, int src_type, float th, int min_w, int min_h, float* corner_pts_x, float* corner_pts_y, int* num, float* c_x, float* c_y, int* c_num);
/// <summary>
/// Low pitch LED position detection interface - file version
/// </summary>
/// <param name="img_path">Input image file path (.tif or .cvraw)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="position_path">Position output file path (.dat or .csv)</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findDotsArrayLowPitchImp(const char* img_path, const char* cfg_json, const char* position_path);

/// <summary>
/// Low pitch LED position detection - memory version with memory return
/// </summary>
/// <param name="w">Image width in pixels</param>
/// <param name="h">Image height in pixels</param>
/// <param name="imgdata">Input image data pointer</param>
/// <param name="type">Image type: CV_8UC1(0), CV_16UC1(2), CV_8UC3(16), CV_16UC3(18)</param>
/// <param name="color">Color channel: GREEN(0), RED(1), BLUE(2)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="col">LED column count</param>
/// <param name="row">LED row count</param>
/// <param name="x_interval">LED pitch in X direction</param>
/// <param name="y_interval">LED pitch in Y direction</param>
/// <param name="angle">Emission area angle</param>
/// <param name="pX">LED X coordinate pointer (absolute coordinates), caller must allocate row*col elements</param>
/// <param name="pY">LED Y coordinate pointer (absolute coordinates), caller must allocate row*col elements</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findDotsArrayLowPitchMemPtsMemReturnMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, CVOLED_COLOR color, const char* cfg_json, int& col, int& row, float& x_interval, float& y_interval, float& angle, double* pX, double* pY);

/// <summary>
/// Find blue LED positions using red LED positions as reference
/// </summary>
/// <param name="img_path">Input image file path (.tif or .cvraw)</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="position_path_r">Red LED position file path (.dat or .csv)</param>
/// <returns>
///     CVLED_SUCCESS(0): Success
///     CVLED_PARAM_E: Parameter error
///     CVLED_INPUT_E: Input image invalid
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL findBluePositionsByRed(const char* img_path, const char* cfg_json, const char* position_path_r);
/// <summary>
/// Morie type 2 algorithm mask generation
/// </summary>
/// <param name="w">Image width in pixels</param>
/// <param name="h">Image height in pixels</param>
/// <param name="type">Image type</param>
/// <param name="imgdata">Input image data pointer</param>
/// <param name="ref_blur_size">Background filter size</param>
/// <param name="pre_blur_size">Smoothing filter size</param>
/// <param name="thh_lcr">LCR threshold</param>
/// <param name="thh_mask_ratio">Smoothed image threshold</param>
/// <param name="mask_path">Output mask path</param>
/// <returns>
///     1: Success
///     Other: Failure
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL int CV_STDCALL MorieType2MaskGen(uint32_t w, uint32_t h, int type, uint8_t* imgdata, int ref_blur_size, int pre_blur_size, double thh_lcr, double thh_mask_ratio, const char* mask_path);
/// <summary>
/// Type 2 Morie filter - memory version
/// </summary>
/// <param name="w">Image width in pixels</param>
/// <param name="h">Image height in pixels</param>
/// <param name="imgdata">Input image data pointer</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
/// <param name="resultdata">Output image data pointer</param>
/// <param name="type">Image type</param>
/// <param name="des_path">Output image path (empty means no output)</param>
/// <returns>
///     1: Success
///     Other: Failure
/// </returns>
/// <remarks>
///     Thread safety: Not thread-safe, external synchronization required for multi-threaded calls
/// </remarks>
CV_EXPORTC CV_MYDLL CVOLED_ERROR CV_STDCALL MorieFilterMemImp(uint32_t w, uint32_t h, uint8_t* imgdata,const char*cfg_json, uint8_t* resultdata, int type, const char* des_path);
/// <summary>
/// WTC test interface
/// </summary>
/// <param name="img_path">Input image file path</param>
/// <param name="cfg_json">Config file path (.cfg) or JSON string</param>
CV_EXPORTC CV_MYDLL void CV_STDCALL bvWtestImp(const char* img_path, const char* cfg_json);
/// <summary>
/// 初始化
/// </summary>
/// <param name="cfg_path"></param>配置文件路径
/// <returns></returns>
CV_EXPORTC CV_MYDLL int CV_STDCALL bvWwtcInit(const char* cfg_path);
/// <summary>
/// 初始化 返回值是HANDLE
/// </summary>
/// <param name="cfg_path"></param>配置文件路径
/// <returns></returns>
CV_EXPORTC CV_MYDLL HANDLE CV_STDCALL bvWwtcInitImp(const char* cfg_path);
/// <summary>
/// 释放接口 ，程序退出时执行
/// </summary>
/// <returns></returns>
CV_EXPORTC CV_MYDLL void CV_STDCALL bvWwtcRelease();
CV_EXPORTC CV_MYDLL void CV_STDCALL bvWwtcReleaseImp(HANDLE handle);
/// <summary>
/// 加载参数，在参数更新时使用
/// </summary>
/// <param name="cfg_path"></param>参数路径
/// <returns></returns>
CV_EXPORTC CV_MYDLL int CV_STDCALL  bvWwtcLoadcfg(const char* cfg_path);
CV_EXPORTC CV_MYDLL int CV_STDCALL  bvWwtcLoadcfgImp(HANDLE handle,const char* cfg_path);
/// <summary>
/// 滤波器内存计算接口，可以每次demura调用一次
/// </summary>
/// <param name="img_path"></param> 输入图像路径
/// <returns></returns>
CV_EXPORTC CV_MYDLL int CV_STDCALL  bvWwtcGetFilter(const char* img_path);
CV_EXPORTC CV_MYDLL int CV_STDCALL  bvWwtcGetFilterImp(HANDLE handle, const char* img_path);
/// <summary>
/// 滤波器计算接口，可以每次demura调用一次
/// </summary>
/// <param name="w"></param>  图像宽
/// <param name="h"></param>  图像高
/// <param name="type"></param> 图像类型 只支持CV_16UC1
/// <param name="imgdata"></param> 图像数据指针
/// <returns></returns> 1 成功，其他失败
CV_EXPORTC CV_MYDLL int CV_STDCALL  bvWwtcGetFilterMem(uint32_t w, uint32_t h, int type, uint8_t* imgdata);
CV_EXPORTC CV_MYDLL int CV_STDCALL  bvWwtcGetFilterMemImp(HANDLE handle, uint32_t w, uint32_t h, int type, uint8_t* imgdata);
/// <summary>
/// wtc转换,内存接口
/// </summary>
/// <param name="w"></param>  图像宽
/// <param name="h"></param>  图像高
/// <param name="type"></param> 图像类型 只支持CV_16UC1
/// <param name="imgdata"></param> 图像数据指针
/// <param name="edge_flatten_level"></param> 边缘处理的参数  0.不处理 
/// <param name="d_w"></param> 结果宽
/// <param name="d_h"></param> 结果高
/// <param name="pR"></param>     r图像数据指针，内存提前分配
/// <param name="pG"></param>     g图像数据指针，内存提前分配
/// <param name="pB"></param>     b图像数据指针，内存提前分配
/// <returns></returns>1 成功，其他失败
CV_EXPORTC CV_MYDLL int CV_STDCALL  bvWwtcDebayerMem(uint32_t w, uint32_t h, int type, uint8_t* imgdata, double edge_flatten_level, uint32_t& d_w, uint32_t& d_h ,uint8_t* pR, uint8_t* pG, uint8_t* pB);
CV_EXPORTC CV_MYDLL int CV_STDCALL  bvWwtcDebayerMemImp(HANDLE handle,uint32_t w, uint32_t h, int type, uint8_t* imgdata, double edge_flatten_level, uint32_t& d_w, uint32_t& d_h, uint8_t* pR, uint8_t* pG, uint8_t* pB);
/// <summary>
/// wtc转换，文件接口
/// </summary>
/// <param name="img_path"></param> 输入图像路径
/// /// <param name="edge_flatten_level"></param> 边缘处理的参数  0.不处理 
/// <param name="r_path"></param>     输出r，g，b图像路径
/// <param name="g_path"></param>
/// <param name="b_path"></param>
/// <returns></returns>1 成功，其他失败
CV_EXPORTC CV_MYDLL int CV_STDCALL  bvWwtcDebayer(const char* img_path, double edge_flatten_level, const char* r_path, const char* g_path, const char* b_path);
CV_EXPORTC CV_MYDLL int CV_STDCALL  bvWwtcDebayerImp(HANDLE handle,const char* img_path, double edge_flatten_level, const char* r_path, const char* g_path, const char* b_path);
/// <summary>
/// cuda的wtc转换
/// </summary>
/// <param name="img_path"></param>
/// /// <param name="edge_flatten_level"></param> 边缘处理的参数  0.不处理 
/// <param name="r_path"></param>
/// <param name="g_path"></param>
/// <param name="b_path"></param>
/// <returns></returns>
CV_EXPORTC CV_MYDLL int CV_STDCALL  bvWwtcDebayerCuda(const char* img_path, double edge_flatten_level, const char* r_path, const char* g_path, const char* b_path);
CV_EXPORTC CV_MYDLL int CV_STDCALL  bvWwtcDebayerCudaImp(HANDLE handle, const char* img_path, double edge_flatten_level, const char* r_path, const char* g_path, const char* b_path);
/// <summary>
/// wtc转换 内存接口
/// </summary>
/// <param name="w"></param>  图像宽
/// <param name="h"></param>  图像高
/// <param name="type"></param> 图像类型 只支持CV_16UC1
/// <param name="imgdata"></param> 图像数据指针
/// /// <param name="edge_flatten_level"></param> 边缘处理的参数  0.不处理 
/// <param name="ctc_csv"></param> ctc文件路径
/// <param name="d_w"></param> 结果宽
/// <param name="d_h"></param> 结果高
/// <param name="pR"></param>     r图像数据指针，内存提前分配
/// <param name="pG"></param>     g图像数据指针，内存提前分配
/// <param name="pB"></param>     b图像数据指针，内存提前分配
/// <returns></returns>1 成功，其他失败
CV_EXPORTC CV_MYDLL int CV_STDCALL  bvWwtcDebayerWithCtcMem(uint32_t w, uint32_t h, int type, uint8_t* imgdata, double edge_flatten_level, const char* ctc_csv,uint32_t&d_w,uint32_t& d_h, uint8_t* pR, uint8_t* pG, uint8_t* pB);
CV_EXPORTC CV_MYDLL int CV_STDCALL  bvWwtcDebayerCudaWithCtcMem(uint32_t w, uint32_t h, int type, uint8_t* imgdata, double edge_flatten_level, const char* ctc_csv, uint32_t& d_w, uint32_t& d_h, uint8_t* pR, uint8_t* pG, uint8_t* pB);
CV_EXPORTC CV_MYDLL int CV_STDCALL  bvWwtcDebayerWithCtcMemImp(HANDLE handle, uint32_t w, uint32_t h, int type, uint8_t* imgdata, double edge_flatten_level, const char* ctc_csv, uint32_t& d_w, uint32_t& d_h, uint8_t* pR, uint8_t* pG, uint8_t* pB);
CV_EXPORTC CV_MYDLL int CV_STDCALL  bvWwtcDebayerCudaWithCtcMemImp(HANDLE handle, uint32_t w, uint32_t h, int type, uint8_t* imgdata, double edge_flatten_level, const char* ctc_csv, uint32_t& d_w, uint32_t& d_h, uint8_t* pR, uint8_t* pG, uint8_t* pB);
/// <summary>
/// wtc转换，文件接口  包含ctc转换
/// </summary>
/// <param name="img_path"></param>输入图像路径
/// /// <param name="edge_flatten_level"></param> 边缘处理的参数  0.不处理 
/// <param name="ctc_csv"></param> ctc文件路径
/// <param name="r_path"></param>  输出r，g，b图像路径
/// <param name="g_path"></param>
/// <param name="b_path"></param>
/// <returns></returns>1 成功，其他失败
CV_EXPORTC CV_MYDLL int CV_STDCALL  bvWwtcDebayerWithCtc(const char* img_path, double edge_flatten_level, const char* ctc_csv, const char* r_path, const char* g_path, const char* b_path);
CV_EXPORTC CV_MYDLL int CV_STDCALL  bvWwtcDebayerWithCtcImp(HANDLE handle, const char* img_path, double edge_flatten_level, const char* ctc_csv, const char* r_path, const char* g_path, const char* b_path);
/// <summary>
/// ctc转换，内存接口
/// </summary>
/// <param name="w"></param>  图像宽
/// <param name="h"></param>  图像高
/// <param name="type"></param> 图像类型 只支持CV_16UC1
/// <param name="imgdata_r"></param> 图像数据指针r
/// <param name="imgdata_g"></param> 图像数据指针g
/// <param name="imgdata_b"></param> 图像数据指针b
/// <param name="ctc_csv"></param> ctc文件路径
/// <param name="pR"></param>     r图像数据指针，内存提前分配，大小与输入一致
/// <param name="pG"></param>     g图像数据指针，内存提前分配，大小与输入一致
/// <param name="pB"></param>     b图像数据指针，内存提前分配，大小与输入一致
/// <returns></returns>1 成功，其他失败
CV_EXPORTC CV_MYDLL int CV_STDCALL  bvWwtcCtcMem(uint32_t w, uint32_t h, int type, uint8_t* imgdata_r, uint8_t* imgdata_g, uint8_t* imgdata_b,const char* ctc_matrix, uint8_t* pR, uint8_t* pG, uint8_t* pB);
/// <summary>
/// ctc 内存接口
/// </summary>
/// <param name="r_in"></param>  输入r，g，b图像路径
/// <param name="g_in"></param>  
/// <param name="b_in"></param>  
/// <param name="ctc_csv"></param> ctc文件路径
/// <param name="r_path"></param>  输出r，g，b图像路径
/// <param name="g_path"></param>
/// <param name="b_path"></param>
/// <returns></returns>1 成功，其他失败
CV_EXPORTC CV_MYDLL int CV_STDCALL  bvWwtcCtc(const char* r_in,const char*g_in,const char*b_in,const char* ctc_matrix, const char* r_path, const char* g_path, const char* b_path);
/// <summary>
/// w转brg函数
/// </summary>
/// <param name="w"></param> 数据宽
/// <param name="h"></param> 数据长
/// <param name="imgdata"></param> 数据指针
/// <param name="cfg_path"></param> 配置参数路径
/// /// <param name="edge_flatten_level"></param> 边缘处理的参数  0.不处理 
/// <param name="ctc_matrix"></param> ctc矩阵路径
/// <param name="type"></param>  数据类型 只支持16UC1
/// <param name="d_w"></param> 结果宽
/// <param name="d_h"></param> 结果高
/// <param name="pR"></param>    输出数据指针  大小，类型与输出一致
/// <param name="pG"></param>
/// <param name="pB"></param>
/// <returns></returns> 1为成功，其他值失败
CV_EXPORTC CV_MYDLL int CV_STDCALL bvWwtcDebayerWithCtcMemALL(uint32_t w, uint32_t h, uint8_t* imgdata, const char* cfg_path, double edge_flatten_level, const char* ctc_matrix, int type, uint32_t &d_w,uint32_t&d_h,uint8_t* pR, uint8_t* pG, uint8_t* pB);

/*
 wtc建议流程
 1，bvWwtcInit 初始化
 2，bvWwtcGetFilter  获得滤波器，第一个灰阶执行一次
 循环执行
 3.bvWwtcDebayerWithCtc
 或者
 bvWwtcDebayer+bvWwtcCtc

*/

/// <summary>
///  debayer raw to RGB RGGB
/// </summary>
/// <param name="w"></param>
/// <param name="h"></param>
/// <param name="type"></param>  图像类型  CV_8UC1 0 CV_16UC1 2
/// <param name="imgdata"></param>  input raw data
/// <param name="color"></param>    1 R 2G 3B
/// <param name="crop_x"></param>  裁剪x起始位置          裁剪区域必须是bayer格式的起始位置，即偶数行偶数列，且为发光区中心区域，不包含边缘和挖孔
/// <param name="crop_y"></param>  裁剪y起始位置
/// <param name="crop_w"></param>  裁剪宽度
/// <param name="crop_h"></param>  裁剪高度
/// <param name="resdata"></param>  output rgb data
/// <returns></returns>
CV_EXPORTC CV_MYDLL int CV_STDCALL DebayerRGB(uint32_t w, uint32_t h, uint8_t* imgdata,int type, int color,uint32_t crop_x, uint32_t crop_y, uint32_t crop_w, uint32_t crop_h, uint8_t* resdata);



