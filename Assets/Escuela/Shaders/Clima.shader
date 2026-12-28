Shader "Hidden/CursedTeacher/Clima"
{
	Properties { _MainTex ("Imagen", 2D) = "white" {} }
	SubShader
	{
		Cull Off ZWrite Off ZTest Always
		Pass
		{
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float _Bordes, _Grano, _Semilla;

			float azar (float2 p)
			{
				p = frac(p * float2(123.34, 456.21) + _Semilla);
				p += dot(p, p + 45.32);
				return frac(p.x * p.y);
			}

			fixed4 frag (v2f_img i) : SV_Target
			{
				fixed4 c = tex2D(_MainTex, i.uv);
				float2 d = (i.uv - 0.5) * float2(1.1, 1);
				c.rgb *= 1 - _Bordes * smoothstep(0.15, 0.75, length(d));
				// El grano se nota mas en las partes medias que en el negro.
				float g = azar(floor(i.uv * _ScreenParams.xy / 1.5) / 1000) - 0.5;
				float luz = dot(c.rgb, fixed3(0.3, 0.59, 0.11));
				c.rgb += g * _Grano * (0.25 + saturate(luz * 2));
				return c;
			}
			ENDCG
		}
	}
}
