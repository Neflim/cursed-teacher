// Cielo de noche con estrellas y luna, se ve desde el patio.
Shader "CursedTeacher/Cielo de noche"
{
	Properties
	{
		_Arriba ("Color arriba", Color) = (0.012,0.02,0.05,1)
		_Horizonte ("Color del horizonte", Color) = (0.05,0.065,0.11,1)
		_Luna ("Hacia donde esta la luna", Vector) = (0.35,1,0.25,0)
	}
	SubShader
	{
		Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
		Cull Off ZWrite Off
		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			fixed4 _Arriba, _Horizonte; float4 _Luna;
			struct v2f { float4 p : SV_POSITION; float3 d : TEXCOORD0; };
			v2f vert (float4 v : POSITION) { v2f o; o.p = UnityObjectToClipPos(v); o.d = v.xyz; return o; }
			float azar (float3 p) { p = frac(p * 0.3183 + 0.1); p *= 17; return frac(p.x * p.y * p.z * (p.x + p.y + p.z)); }
			fixed4 frag (v2f i) : SV_Target
			{
				float3 d = normalize(i.d);
				fixed3 c = lerp(_Horizonte.rgb, _Arriba.rgb, saturate(d.y * 1.4));
				float3 q = d * 90, celda = floor(q);
				float a = azar(celda);
				float punto = 1 - smoothstep(0.05, 0.22, length(frac(q) - 0.5));
				c += step(0.965, a) * punto * (0.35 + 0.65 * frac(a * 91)) * saturate(d.y * 3);
				float l = dot(d, normalize(_Luna.xyz));
				c += fixed3(0.95, 0.96, 0.9) * smoothstep(0.9988, 0.9991, l) + fixed3(0.10, 0.13, 0.2) * pow(saturate(l), 90);
				return fixed4(c, 1);
			}
			ENDCG
		}
	}
}
