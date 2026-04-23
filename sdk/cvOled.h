#pragma once
#include"cvEnum.h"
#include<windows.h>
#include<stdint.h>
#define MYDLL _declspec(dllexport)
#define EXPORTC extern "C"
#define STDCALL __stdcall


//接口初始化函数
EXPORTC MYDLL void STDCALL CvOledInit();
EXPORTC MYDLL void STDCALL CvOledInitWithLogPath(const char* log_path);
//释放资源
EXPORTC MYDLL void STDCALL CvOledRealse();


/*
创建 实例
@json :字符串类型， json字符串，参数
@path :保存路径
返回值 :句柄
*/

EXPORTC MYDLL HANDLE STDCALL CvOledProcessCreate(const char* json);
/*
释放实例
handle 句柄
*/

EXPORTC MYDLL BOOL  STDCALL cvOledProcessRelease(HANDLE handle);
/*
加载参数
@handle 句柄
@json   json字符串参数
*/

EXPORTC MYDLL CVOLED_ERROR CvOledLoadParam(HANDLE handle, const char* json);
//定位灯珠
// handle 句柄
//w,h type 输入图像数据的长宽和类型 CV_8UC1 0 CV_16UC1 2 CV8UC3 16 CV16UC3 18
//imgdata 图像数据
//图像的颜色 B G R  0，1，2
//

EXPORTC MYDLL CVOLED_ERROR STDCALL CvfindDotsArray(HANDLE handle, uint32_t w, uint32_t h, uint8_t* imgdata, int type, CVOLED_COLOR color);
/*
提取像素值
/ handle 句柄
//w,h type 输入图像数据的长宽和类型 CV_8UC1 0 CV_16UC1 2 CV8UC3 16 CV16UC3 18
//imgdata 图像数据
//w_rebuilt，h_rebuild ,输出图像数据的长宽和类型
//rebuiltdata           输出图像数据
//
//color 图像的颜色 B G R  0，1，2
//exp   曝光时间
//des_path  保存数据路径  "" 空字符串不保存
*/

EXPORTC MYDLL CVOLED_ERROR STDCALL CvRebuildPixels(HANDLE handle, uint32_t w, uint32_t h, uint8_t* imgdata, uint32_t* w_rebuilt, uint32_t* h_rebuilt, uint8_t* rebuiltdata, int type, CVOLED_COLOR color, float exp, const char* des_path);

/*
灰尘查找
/ handle 句柄
//w,h type 输入图像数据的长宽和类型 CV_8UC1 0 CV_16UC1 2 CV8UC3 16 CV16UC3 18
//imgdata 图像数据
//color 图像的颜色 B G R  0，1，2
*/

EXPORTC MYDLL CVOLED_ERROR STDCALL CvfindParticles(HANDLE handle, uint32_t w, uint32_t h, uint8_t* imgdata, int type, CVOLED_COLOR color);
/*
填充灰尘
/ handle 句柄
//w,h type 输入图像数据的长宽和类型 CV_8UC1 0 CV_16UC1 2 CV8UC3 16 CV16UC3 18
//imgdata 输入图像数据
//resultdata 输出图像数据
//color 图像的颜色 B G R  0，1，2
//path  保存数据路径  "" 空字符串不保存
//fill_mode  1，2 两种
*/

EXPORTC MYDLL CVOLED_ERROR STDCALL CvfillParticles(HANDLE handle, uint32_t w, uint32_t h, uint8_t* imgdata, uint8_t* resultdata, int type, int fill_mode, CVOLED_COLOR color, const char* path);
/*
摩尔纹处理函数
/ handle 句柄
//w,h type 输入图像数据的长宽和类型 CV_8UC1 0 CV_16UC1 2 CV8UC3 16 CV16UC3 18
//imgdata 输入图像数据
//resultdata 输出图像数据
//des_path  保存数据路径  "" 空字符串不保存
*/

EXPORTC MYDLL CVOLED_ERROR STDCALL CvMorieFilter(HANDLE handle, uint32_t w, uint32_t h, uint8_t* imgdata, uint8_t* resultdata, int type, const char* des_path);
//	计算q轴角度偏差
/*
//返回值是四个边综合的平转角度
//handle, 对应前处理对象的句柄
//imageWidth,imageHeight,输入图片宽,高
//data,输入图片的字节数据
//imgType,输入图片类型
//threshold，默认16，默认值需要在调用前显式处理；
//ContourFilter，默认10000，该参数暂时不起作用，参数后移
//maxDiff，默认100，该参数暂时未知定义，保留改参数，实际不用；
//degreeLimit，默认10，拟改类型为float，保留改参数，实际不用；
//saveImage，是否保存图片，保存在param.dbg_option.log_path指定文件夹下；
*/
EXPORTC MYDLL float STDCALL plateFormAdjust(HANDLE handle, int imageWidth, int imageHeight, uint8_t* data, int imgType, int threshold, int ContourFilter, float maxDiff, float degreeLimit, bool saveImage);

//	计算AA
/*
// handle, 对应前处理对象的句柄
// width,输入图片的宽度
// height，输入图片的高度
// data，输入图片的字节数组
// img_type,输入图片的类型
// diff_width，输出锚点像素上下方向的像素差
// diff_height，输出锚点像素左右方向的像素差
// fourPointsXY，输出4个锚点像素的坐标值，顺序为左上xy，右上xy，左下xy，右下xy,数组长度为8；
*/
EXPORTC MYDLL void STDCALL calPerpendicularity(HANDLE handle, int width, int height, uint8_t* data, int img_type, bool need_repositioning, double& diff_width, double& diff_height, double* fourPointsXY);


//	检查产品（屏幕）花屏 / 异常显示，如发现花屏，则返回CVOLED_ERROR::PATTERN_E
// cameraIdx，相机编号
//colorType，pattern颜色，R/G/B/W
//grayLevel，pattern灰度
// imgdata, 输入提取图
// camWidth，输入图像宽	输入提取图（屏幕分辨率图）
// camHeight，输入图像高	同上
// dataTypeIn，5，F32C1
//outDir，有异常的时候存储图片，完整路径文件名
EXPORTC MYDLL CVOLED_ERROR STDCALL inspectOneSampleAbnormalPanel(int cameraIdx, int colorType, int grayLevel, uint8_t* imgdata, int camWidth, int camHeight, int dataTypeIn, const char* outDir);

//	计算清晰度，从原图的某个区域选择一定面积的数据进行数据
/*
* 计算图片聚焦指数
//handle, 对应前处理对象的句柄
	//dataIn是 重组图的字节数据
	//width是dataIn对应图片的宽度
	//height是dataIn对应图片的宽度
	//imgType,输入图片的类型
*/
EXPORTC MYDLL double STDCALL Articulation(HANDLE handle, uint8_t* dataIn, int width, int height, int imgType);

//	从输入图片中选中一部分来计算灰度值
/*
//handle, 对应前处理对象的句柄
	//data:输入图片字节数据，原图
	//inputWidth原图宽
//inputHeight原图高
//imgType，输入图片类型
	//水平起始位置，图片选择区域
	//垂直起始位置，图片选择区域
	//水平宽度，图片选择区域
//垂直高度，图片选择区域
// qualifiedGrayLevel，合格灰阶阈值，灰阶均值大于该值返回true，否则false
	//返回值，正常返回整型灰阶均值，如返回负数则表示报错，具体报错原因查看log。
*/
EXPORTC MYDLL int STDCALL GetAverageGray(HANDLE handle, uint8_t* data, int inputWidth, int inputHeight, int imgType, int startW, int startH, int validWidth, int validHeight);

//	将图片数据保存bmp文件，主要用于aa区检查失败，q轴调整失败时的图片记录
/*
//将图片数据保存bmp文件，主要用于aa区检查失败，q轴调整失败时的图片记录
//handle, 对应前处理对象的句柄
//data:输入图片数据, 类型uint8
//宽
//高
//路径，完整文件名，包含图片文件的扩展名
*/
EXPORTC MYDLL bool STDCALL saveImageGray(HANDLE handle, uint8_t* data, int width, int height, const char* filename);

//	侧光开启异常没有包含在本文档，推荐采用视彩目前的报错类型反馈给上位机软件，上位机中断整个demura流程重新开始，或者上位机自主进行关闭光源动作再次拍图尝试。
/*
	侧光开启异常没有包含在本文档，推荐采用视彩目前的报错类型反馈给上位机软件，上位机中断整个demura流程重新开始，或者上位机自主进行关闭光源动作再次拍图尝试。
	//handle, 对应前处理对象的句柄
	//data:输入图片字节数据，原图
	//inputWidth原图宽
	//inputHeight原图高
	//imgType，输入图片类型
	*/
EXPORTC MYDLL bool STDCALL isExtLitsAccendentlyON(HANDLE handle, uint8_t* data, int inputWidth, int inputHeight, int imgType);

//	将U16的图像数据转换为U8的图像数据
/*
//handle, 对应前处理对象的句柄
// data16，输入的U16数据；
// data8，输出的U8数据；
//scale，转换比例，一般是1/256，原生图片实际12bit时，设为1/16；
*/
EXPORTC MYDLL bool STDCALL imgConvertU16toU8(HANDLE handle, uint8_t* data16, uint8_t* data8, uint64_t n_pixels, double scale);

//	从全图上取局部关注区域图片
/*
//handle, 对应前处理对象的句柄
//data:输入图片字节数据，原图
//inputWidth原图宽
//inputHeight原图高
//imgType，输入图片类型
// rstData,输出图片数据
//水平起始位置，图片选择区域
//垂直起始位置，图片选择区域
//水平宽度，图片选择区域
//垂直高度，图片选择区域
*/
EXPORTC MYDLL bool STDCALL imgGetRoiImage(HANDLE handle, uint8_t* data, int inputWidth, int inputHeight, int imgType, uint8_t* rstData, int startW, int startH, int validWidth, int validHeight);

//获得图片的长度
//path 图片地址
//uint64_t 图片长度 字节为单位
EXPORTC MYDLL uint64_t STDCALL loadPictureMemLength(const char* path);
//加载图片
//path 地址
// w,h 宽和高
//imgdata 图像数据指针
EXPORTC MYDLL int STDCALL loadPicture(const char* path, uint32_t* w, uint32_t* h,uint32_t *type, uint8_t* imgdata);
/*
测试接口
*/
EXPORTC MYDLL void STDCALL CvTest(void);
/*
输出外接4边形的4个顶点坐标
//handle, 对应前处理对象的句柄
//w,h type 输入图像数据的长宽和类型 CV_8UC1 0 CV_16UC1 2 CV8UC3 16 CV16UC3 18
//imgdata 图像数据
//color  0 blur,1 green 2,red        输入图像是3通道的话，需要选择用哪个通道来计算顶点
x,y 4个顶点的坐标
*/
EXPORTC MYDLL CVOLED_ERROR STDCALL CvGetMinAreaQuard(HANDLE handle, uint32_t w, uint32_t h, uint8_t* imgdata, int type,CVOLED_COLOR color,double *X,double *Y );
//固定缺陷检测，传入最新最高灰阶提取并灰尘填充后的图片
/*
//handle, 对应前处理对象的句柄
//w,h type 输入图像数据的长宽和类型 CV_8UC1 0 CV_16UC1 2 CV8UC3 16 CV16UC3 18
//imgdata 图像数据
*/
EXPORTC MYDLL CVOLED_ERROR STDCALL B7ConsistantStainMonitoring(HANDLE handle, uint32_t w, uint32_t h, uint8_t* imgdata, int type);
/*
* 固定缺陷检测初始化
* handle, 对应前处理对象的句柄
*/
EXPORTC MYDLL void STDCALL B7ConsistantStainMonitoringInitialize(HANDLE handle);
/*
自滤尘灰尘查找
 / handle 句柄
//w,h type 输入图像数据的长宽和类型 CV_8UC1 0 CV_16UC1 2 CV8UC3 16 CV16UC3 18
//imgdata 图像数据
//color 图像的颜色 B G R  0，1，2
*/
EXPORTC MYDLL CVOLED_ERROR STDCALL CvfindParticlesSelfCheck(HANDLE handle, uint32_t w, uint32_t h, uint8_t* imgdata, int type, CVOLED_COLOR color);
/*
填充自滤尘
// handle 句柄
//w,h type 输入图像数据的长宽和类型 CV_32FC1  5
//imgdata 输入图像数据
//resultdata 输出图像数据
//color 图像的颜色 B G R  0，1，2
//path  保存数据路径  "" 空字符串不保存
//fill_mode  1，2 两种
*/
EXPORTC MYDLL CVOLED_ERROR STDCALL CvfillParticlesSelfCheck(HANDLE handle, uint32_t w, uint32_t h, uint8_t * imgdata, uint8_t * resultdata, int type, CVOLED_COLOR color, const char* path);
/// <summary>
/// 将提取结果转换位整形
/// </summary>
/// <param name="w"></param>               w,h type 输入图像数据的长宽
/// <param name="h"></param>
/// <param name="imgdata"></param>         输入图像数据
/// <param name="resultdata"></param>      输出数据
/// <param name="ref_base"></param>        归一化的中心值
/// <param name="type"></param>            type 输入图像数据类型 opencv
/// <param name="path"></param>            
/// <returns></returns>                    
EXPORTC MYDLL CVOLED_ERROR STDCALL normalizeConvert2intB7(uint32_t w, uint32_t h, uint8_t* imgdata, uint8_t* resultdata, int ref_base, int type, const char* path);

/*
输出外接4边形的4个顶点坐标
//w,h type 输入图像数据的长宽和类型 CV_8UC1 0 CV_16UC1 2 CV8UC3 16 CV16UC3 18
//imgdata 图像数据
cfg_json 配置文件路径(文件名后缀需要为.cfg)或者 json字符串
x,y 4个顶点的坐标
*/
EXPORTC MYDLL CVOLED_ERROR STDCALL getMinAreaQuardMemImp(uint32_t w, uint32_t h, uint8_t* imgdata, int type, CVOLED_COLOR color, const char* cfg_json, double* x, double* y);
/// <summary>
/// 输出外接4边形的4个顶点坐标
/// </summary>
/// <param name="img_path"></param>  输入图像路径
/// <param name="cfg_json"></param>cfg_json 配置文件路径(文件名后缀需要为.cfg)或者 json字符串
/// <param name="x"></param>       x,y 4个顶点的坐标
/// <param name="y"></param>
/// <returns></returns>
EXPORTC MYDLL CVOLED_ERROR STDCALL getMinAreaQuardImp(const char* img_path, const char* cfg_json, double* x, double* y);

/// <summary>
/// 提取图旋转
/// </summary>
/// <param name="handle"></param>  句柄
/// <param name="w"></param>       输入图像宽
/// <param name="h"></param>       输入图像高
/// <param name="imgdata"></param> 输入图像指针
/// <param name="resultdata"></param> 输出图像结果
/// <param name="type"></param>       输入图像类型
/// <param name="des_path"></param>   输出图像路径 ，为空不保存
/// <returns></returns>CVOLED_ERROR 
EXPORTC MYDLL CVOLED_ERROR STDCALL CvRotate(HANDLE handle, uint32_t w, uint32_t h, uint8_t* imgdata, uint8_t* resultdata, int type, const char* des_path);
/// <summary>
/// 外光源检测
/// </summary>
/// <param name="handle"></param>  句柄
/// <param name="w"></param>       输入图像宽
/// <param name="h"></param>       输入图像高
/// <param name="type"></param>    输入图像类型
/// <param name="imgdata"></param> 输入图像指针
/// <returns></returns>
EXPORTC MYDLL CVOLED_ERROR STDCALL CvCheckExtLight(HANDLE handle, uint32_t w, uint32_t h,int type, uint8_t* imgdata);
/// <summary>
/// 后处理弧边处理
/// </summary>
/// <param name="handle"></param>  句柄
/// <param name="w"></param>       输入图像宽
/// <param name="h"></param>       输入图像高
/// <param name="imgdata"></param> 输入图像指针
/// <param name="resultdata"></param>  输出图像结果
/// <param name="type"></param>     输入图像类型
/// <param name="color"></param>    输入图颜色 
/// <param name="des_path"></param> 输出图像路径 ，为空不保存
/// <returns></returns>   
EXPORTC MYDLL CVOLED_ERROR STDCALL CvNormalizeArcEdges(HANDLE handle, uint32_t w, uint32_t h, uint8_t* imgdata, uint8_t* resultdata, int type, CVOLED_COLOR color, const char* des_path);
/// <summary>
/// 后处理边缘优化
/// </summary>
/// <param name="handle"></param>  句柄
/// <param name="w"></param>       输入图像宽
/// <param name="h"></param>       输入图像高
/// <param name="imgdata"></param> 输入图像指针
/// <param name="resultdata"></param>  输出图像结果
/// <param name="type"></param>     输入图像类型
/// <param name="color"></param>    输入图颜色 
/// <param name="des_path"></param> 输出图像路径 ，为空不保存
/// <returns></returns>
EXPORTC MYDLL CVOLED_ERROR STDCALL CvFancyEdges(HANDLE handle, uint32_t w, uint32_t h, uint8_t* imgdata, uint8_t* resultdata, int type, CVOLED_COLOR color, const char* des_path);
/// <summary>
/// 后处理蓝红输出2倍插值
/// </summary>
/// <param name="handle"></param>  句柄
/// <param name="w"></param>       输入图像宽
/// <param name="h"></param>       输入图像高
/// <param name="imgdata"></param> 输入图像指针
/// <param name="resultdata"></param>  输出图像结果
/// <param name="type"></param>     输入图像类型
/// <param name="color"></param>    输入图颜色 
/// <param name="direction"></param>    插值方向，1 列增加，0 行增加
/// <param name="des_path"></param> 输出图像路径 ，为空不保存
/// <returns></returns>
EXPORTC MYDLL CVOLED_ERROR STDCALL CvInterRB(HANDLE handle, uint32_t w, uint32_t h, uint8_t* imgdata, uint8_t* resultdata, int type, CVOLED_COLOR color,int direction, const char* des_path);
/// <summary>
/// 单独提取功能
/// </summary>
/// <param name="handle"></param>  句柄
/// <param name="w"></param>       输入图像高
/// <param name="h"></param>       输入图像宽
/// <param name="imgdata"></param> 输入图像指针
/// <param name="w_rebuilt"></param> 输出图像宽
/// <param name="h_rebuilt"></param> 输出图像高
/// <param name="rebuiltdata"></param> 输出图像结果
/// <param name="type"></param>   输入图像类型
/// <param name="color"></param>  输入图像颜色
/// <param name="exp"></param>    曝光时间
/// <param name="des_path"></param> 输出图像路径 ，为空不保存
/// <returns></returns>
EXPORTC MYDLL CVOLED_ERROR STDCALL CvRebuildPixelsWithOutPostProc(HANDLE handle, uint32_t w, uint32_t h, uint8_t* imgdata, uint32_t* w_rebuilt, uint32_t* h_rebuilt, uint8_t* rebuiltdata, int type, CVOLED_COLOR color, float exp, const char* des_path);
/// <summary>
/// 生成模拟图片
/// </summary>
/// <param name="root_path"></param>
/// <param name="pic_num"></param>
/// <param name="type"></param>
/// <param name="files_tif"></param>
/// <param name="exps"></param>
/// <param name="gray_levels"></param>
/// <param name="g_min"></param>
/// <param name="g_max"></param>
/// <param name="gamma"></param>
/// <param name="minLv"></param>
/// <returns></returns>
EXPORTC MYDLL void generatSimulationPic(const char* root_path, int pic_num, int type, const char** files_tif, float* exps, int* gray_levels, float g_min, float g_max, float gamma, float minLv);

