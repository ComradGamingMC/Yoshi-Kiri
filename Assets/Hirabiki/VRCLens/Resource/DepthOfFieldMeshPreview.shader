Shader "Hirabiki/VRCLens/Mesh Preview"
{
	Properties
	{
		_RenderTex ("Render Texture", 2D) = "black" {}
		// _OutputTex ("Output Texture", 2D) = "black" {}
		_MainTex ("Shader blocked texture (None)", 2D) = "white" {}
		[Enum(Hide,1,Show,0)] _HideMonitor ("Head-Up Preview", float) = 1
		_PreviewScale ("Vertex Scale", range(0,1)) = 0
		_OffsetPitch ("HUP Pitch offset", range(-45, 45)) = 0
		_OffsetYaw ("HUP Yaw offset", range(-45, 45)) = 0
		
		[Header(Toggles)]
		[Enum(VR,0,Desktop,1)] _IsDesktopMode ("Overlay Mode", float) = 0
		[Enum(Hidden,3,Center,0,Corner,1,Stream,2)] _PreviewPosMode ("Overlay View", float) = 0
		[Enum(Landscape,0,Portrait,1)] _PreviewOrientation ("Overlay Orientation", float) = 0
		
		[HideInInspector] [Enum(Disabled,0,Enabled,1)] _IsDirectStream ("Direct Cast (echo)", float) = 0.0
	}
	SubShader
	{
		Tags
		{
			"RenderType" = "Opaque"
			"Queue" = "Overlay+1000"
		}
		LOD 100
		
		// PASS 2
		// Camera: VRC Camera (1280x720) | VR: Normal Viewfinder
		Pass
		{
			ZClip False
			
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			struct appdata
			{
				float4 vertex : POSITION;
				float2 uv : TEXCOORD0;
				UNITY_VERTEX_INPUT_INSTANCE_ID //SPS-I
			};

			struct v2f
			{
			float2 uv : TEXCOORD0;
			float4 pos : SV_POSITION;
			UNITY_VERTEX_OUTPUT_STEREO //SPS-I
			};
			
			sampler2D _MainTex, _RenderTex;
			uniform float _PreviewScale;
			uniform bool _IsDirectStream;
			
			//VRC Shader Globals [Taking photo via VRCCam != 3] [F12 while VRCCam active == 0]
			uniform float _VRChatCameraMode; // 0=YourVP / 1=VRCCam_InVR / 2=VRCCam_In2D / 3=F12_Screenshot
			uniform float _VRChatMirrorMode; // 0=Normal / 1=Mirror_InVR / 2=Mirror_In2D
			
			v2f vert(appdata v)
			{
				v2f o;
				UNITY_SETUP_INSTANCE_ID(v); //SPS-I
				UNITY_INITIALIZE_OUTPUT(v2f, o); //SPS-I
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); //SPS-I
				float4 stereoVertexScale = float4(_PreviewScale, _PreviewScale * 0.5625, 0, 1);
#ifdef USING_STEREO_MATRICES
				// Make the mesh preview only visible in VR, and is scaled back down by 1/1024
				//o.pos = UnityObjectToClipPos(v.vertex * float4(0.0009765625, 0.0009765625, 0, 1));
				o.pos = UnityObjectToClipPos(v.vertex * stereoVertexScale);
				o.uv = v.uv;
				
				// CAUSE IDENTIFIED: Excessively big object get culled. Making actual object normal size solved the issue.
				// But this pose another issue - the viewfinder must touch frustrum of the camera to deliver the image
				// A fix is to untick Dynamic Occlusion.
#else
#define FOVTEST(x) (abs(unity_CameraProjection._m00 - x) < x * 0.00001) // x = [1/tan(H.FOV/2)] -> deg
				float is1280x720Cam = _VRChatCameraMode != 0;
				/*
				float is1280x720Cam = (abs(unity_CameraProjection._m11 - 1.73205080757) < 0.00002) // desktop camera
					|| FOVTEST(0.5714285) // 120.51106 deg hori. // VRC camera WIDE
					|| FOVTEST(1.2857140) // 75.75076 deg hori.  // VRC camera zoom reset
					|| FOVTEST(4.2857125);// 26.26754 deg hori.  // VRC camera TELE
					*/
#undef FOVTEST
				is1280x720Cam *= all(_ScreenParams.xy == half2(1280, 720)) // Is 1280x720 camera
					&& unity_OrthoParams.w == 0.0 && _ProjectionParams.y < 0.050001 && all(unity_CameraProjection._m20_m21 == 0.0) // AND is Perspective AND Far-Plane <= 0.05
					&& !_IsDirectStream; // AND DirectStream is off
				o.pos = mul(UNITY_MATRIX_P, v.vertex * float4(16,16,0,1) * is1280x720Cam + float4(0.0, 0.0, -_ProjectionParams.y, 0.0));
				
				float4 rawPos = ComputeNonStereoScreenPos(o.pos);
				float2 scrUVRaw = rawPos.xy / rawPos.w;
				o.uv = scrUVRaw;
#endif
				return o;
			}
			
			half4 frag(v2f i) : SV_Target
			{
				half4 col = tex2D(_RenderTex, i.uv);
				return col;
			}

			ENDCG
		}
		
		// PASS 3 ---- Should be totally possible to merge with PASS 2
		// Camera: [NONE] | VR: Head-Up Display
		Pass
		{
			
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			struct appdata
			{
				float4 vertex : POSITION;
				float2 uv : TEXCOORD0;
				UNITY_VERTEX_INPUT_INSTANCE_ID //SPS-I
			};

			struct v2f
			{
				float2 uv : TEXCOORD0;
				float4 pos : SV_POSITION;
				UNITY_VERTEX_OUTPUT_STEREO //SPS-I
			};
			
			sampler2D _MainTex, _RenderTex;
			uniform float _OffsetPitch, _OffsetYaw;
			uniform bool _HideMonitor;
			uniform bool _PreviewOrientation;
			
			float angleAverage(float a, float b) {
				float threshold = 0.7854; // 45 degrees
				a = abs(a - b > threshold) ? abs(a) * sign(b) : a;
				return (a + b) * 0.5;
			}
			float4 vertexRotPitch(float4 p, float t) {
				return mul(float4x4(
					 1.0000, 0.0000, 0.0000, 0.0,
					 0.0000, cos(t), sin(t), 0.0,
					 0.0000,-sin(t), cos(t), 0.0,
					 0.0000, 0.0000, 0.0000, 1.0
				), p);
			}
			float4 vertexRotYaw(float4 p, float t) {
				return mul(float4x4(
					 cos(t), 0.0000, sin(t), 0.0,
					 0.0000, 1.0000, 0.0000, 0.0,
					-sin(t), 0.0000, cos(t), 0.0,
					 0.0000, 0.0000, 0.0000, 1.0
				), p);
			}
			float getPitch(float4x4 mat) {
				return -asin(mat._32);
			}
			float getYaw(float4x4 mat) {
				float yaw = UNITY_PI - acos(clamp(mat._33 / sqrt(1.0-mat._32*mat._32), -1.0, 1.0));
				yaw = mat._31 > 0.0 ? -yaw : yaw;
				return yaw;
			}
			
			v2f vert(appdata v)
			{
				v2f o;
				UNITY_SETUP_INSTANCE_ID(v); //SPS-I
				UNITY_INITIALIZE_OUTPUT(v2f, o); //SPS-I
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); //SPS-I
				o.uv = v.uv;
#ifdef USING_STEREO_MATRICES
				if(_HideMonitor) {
					o.pos = float4(0,0,0,1);
					return o;
				}
				float ipd = distance(unity_StereoMatrixV[0]._m03_m13_m23, unity_StereoMatrixV[1]._m03_m13_m23);
				float4 orient = _PreviewOrientation ? float4(3.84, -2.16, 0, 1) : float4(3.84, 2.16, 0, 1);
				orient.xyz *= ipd * 2.0;
				
				float4 avgPos = float4(unity_StereoWorldSpaceCameraPos[0] + unity_StereoWorldSpaceCameraPos[1], 0.0) * 0.5;
				float4 vPos = v.vertex * orient;
				vPos.xy = _PreviewOrientation ? vPos.yx : vPos.xy;
				float4 vOff = float4(0.0, 0.0, ipd * 12, 0.0);
				
				float pitchOffset = 0.0; //0.418879;// 24 degrees up  //-0.104719755; // 6 deg
				//float viewPitch = smoothstep(-0.7854, 0.7854, getPitch(unity_StereoMatrixV[1]) + pitchOffset) * 2.0944 - 1.0472 + pitchOffset;
				
				float viewPitch = angleAverage(getPitch(unity_StereoMatrixV[0]), getPitch(unity_StereoMatrixV[1])) + _OffsetPitch * 0.0174532925;
				//viewPitch += sign(viewPitch) * 0.5236 + pitchOffset;
				float viewYaw = angleAverage(getYaw(unity_StereoMatrixV[0]), getYaw(unity_StereoMatrixV[1])) + _OffsetYaw * 0.0174532925;
				//viewYaw = round(viewYaw * 1.90985932) * 0.523598776 + _OffsetYaw * 0.0174532925; // round(Red -> Deg/30) Deg/30 -> Rad
				
				vPos = vertexRotPitch(vPos, viewPitch);
				vPos = vertexRotYaw(vPos, viewYaw);
				
				vOff = vertexRotPitch(vOff, viewPitch);
				vPos += vertexRotYaw(vOff, viewYaw);
				vPos += avgPos;
				o.pos = mul(UNITY_MATRIX_VP, vPos);
#else
				o.pos = float4(0,0,0,1);
#endif
				return o;
			}
			
			half4 frag(v2f i) : SV_Target
			{
#ifdef USING_STEREO_MATRICES
				half4 col = tex2D(_RenderTex, i.uv);
				return col;
#endif
				return half4(0,0,0,0);
			}

			ENDCG
		}
	}
}