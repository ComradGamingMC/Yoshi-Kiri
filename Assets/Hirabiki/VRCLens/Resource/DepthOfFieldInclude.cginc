#ifndef _VRCLensInclude
#define _VRCLensInclude

uniform float4 _RenderTex_TexelSize;
uniform bool _IsDesktopMode;
uniform int _IsDirectStream;
uniform float _PreviewPosMode;

//VRC Shader Globals [Taking photo via VRCCam != 3] [F12 while VRCCam active == 0]
uniform float _VRChatCameraMode; // 0=YourVP / 1=VRCCam_InVR / 2=VRCCam_In2D / 3=F12_Screenshot
uniform float _VRChatMirrorMode; // 0=Normal / 1=Mirror_InVR / 2=Mirror_In2D

struct appdata
{
	float2 uv : TEXCOORD0;
	float4 vertex : POSITION;
	UNITY_VERTEX_INPUT_INSTANCE_ID //SPS-I
};

struct v2f
{
	float2 uv : TEXCOORD0;
	float4 pos : SV_POSITION;
	UNITY_VERTEX_OUTPUT_STEREO //SPS-I
};

v2f vert(appdata v)
{
	v2f o;
	UNITY_SETUP_INSTANCE_ID(v); //SPS-I
	UNITY_INITIALIZE_OUTPUT(v2f, o); //SPS-I
	UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); //SPS-I
#if defined(USING_STEREO_MATRICES)
	o.pos = float4(0,0,0,1);
	o.uv = v.uv;
#else
    bool isNotWindowed = !_IsDesktopMode || _VRChatCameraMode != 0 || floor(_PreviewPosMode) == 2;
	// VRC Shader Globals saves the day
	float isCam = (frac(atan(1.0/unity_CameraProjection._m11) * 114.5915590262 + 0.004) < 0.008 // Integer desktop vertical FOV
		&& unity_CameraProjection._m11 < 2.1494020533 && unity_CameraProjection._m11 > 0.8376136215) // 49.9~100.1 vertical FOV
		|| _VRChatCameraMode != 0; // Not Desktop POV
	
	isCam *= unity_OrthoParams.w == 0.0 && _ProjectionParams.y < 0.050001 && (any(_ScreenParams.xy != half2(1280, 720)) || _IsDirectStream == 1) && isNotWindowed;
    isCam += unity_OrthoParams.w == 1.0 && abs(unity_OrthoParams.y + 0.007) < 0.0005; // VRCL Aux Camera (Preview) passthrough
    isCam *= all(unity_CameraProjection._m20_m21 == 0.0); // _VRChatMirrorMode == 0; It ain't broke, and doesn't have conflicts
	
	o.pos = mul(UNITY_MATRIX_P, v.vertex * float4(16,16,0,1) * isCam + float4(0.0, 0.0, -0.001 -_ProjectionParams.y, 0.0));
	float4 rawPos = ComputeNonStereoScreenPos(o.pos);
	float2 scrUVRaw = rawPos.xy / rawPos.w;
	o.uv = scrUVRaw;
#endif
	return o;
}

#endif