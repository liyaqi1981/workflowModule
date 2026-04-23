#pragma once
//
//错误类型
enum class CVOLED_ERROR
{
	CVLED_SUCCESS = 0,
	CVLED_PARAM_E,   //参数错误
	CVLED_INPUT_E,   //输入错误
	CVLED_SCRREN_NOT_SUPPORT, //屏幕类型不支持 
	CVLED_INIT_E,     //初始化错误
	SAVE_E,           //保存文件错误
	OUT_OF_BOUNDRY,   //越界
	ALGORITHM_E,      //算法错误
	MORIE_E,		// 摩尔纹
	PARTICLE_E,		//灰尘检测错误
	EXT_LIGHT_E,	//侧光点亮异常
	FOCUS_E,		//清晰度异常、聚焦异常
	AAROT_E,		//AA区平转
	PERPENDICULAR_E,	//垂直不佳
	PATTERN_E,		//显示画面错误
	DONGLE_E,		//加密狗缺失
	BLACKSCREEN_E,   //黑屏错误，屏幕没有点亮
	VH_LINE_E,       //横竖线检测
	CONSISTANT_STAIN_E,	//固定位置缺陷
	MURA_E,              //mura错误
	PARTICLE_WARN,        //灰尘检测警告,一般不需要中止流程
	POSITION_QUALITY_E,    //定位质量差
	CVLED_BUILD_E         // 提取错误
};
enum class CVOLED_COLOR
{
	BLUE = 0,
	GREEN = 1,
	RED = 2,
	WHITE = 3
};