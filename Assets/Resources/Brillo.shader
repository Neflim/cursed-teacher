// Multiplica lo que ya esta dibujado en pantalla: 1 = igual, 2 = el doble, 0.5 = la mitad.
Shader "Hidden/CursedTeacher/Brillo"
{
	Properties
	{
		[PerRendererData] _MainTex ("Textura", 2D) = "white" {}
		_Brillo ("Brillo", Float) = 1
	}
	SubShader
	{
		Tags { "Queue"="Overlay" "RenderType"="Transparent" "IgnoreProjector"="True" }
		Cull Off
		ZWrite Off
		ZTest Always
		Blend DstColor SrcColor, Zero One
		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			float _Brillo;
			float4 vert (float4 v : POSITION) : SV_POSITION { return UnityObjectToClipPos(v); }
			fixed4 frag () : SV_Target { return fixed4((_Brillo * 0.5).xxx, 1); }
			ENDCG
		}
	}
}
