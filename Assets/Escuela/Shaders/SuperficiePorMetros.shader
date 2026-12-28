// Pinta segun la posicion en el mundo, no segun la forma del objeto.
// Por eso la textura nunca se estira, aunque la pared sea un cubo agrandado.
Shader "CursedTeacher/Superficie por metros"
{
	Properties
	{
		_Color ("Color", Color) = (1,1,1,1)
		_MainTex ("Textura", 2D) = "gray" {}
		[Normal] _BumpMap ("Relieve", 2D) = "bump" {}
		_Rugosidad ("Rugosidad (canal verde)", 2D) = "gray" {}
		_Metros ("Metros que ocupa la textura", Float) = 2
		_Unidades ("Unidades de Unity por metro", Float) = 12.8
		_Fuerza ("Fuerza del relieve", Range(0,2)) = 1
		_Lustre ("Lustre", Range(0,1)) = 0.3
		[Toggle] _SoloDibujo ("Usar solo el color elegido (la textura da las manchas)", Float) = 1
		_Medio ("Gris medio de la textura", Range(0.05,1)) = 0.5

		_Junta ("Juntas de baldosa: metros por baldosa (0 = sin juntas)", Float) = 0

		[Header(Zocalo pintado)]
		_ColorZocalo ("Color del zocalo", Color) = (0.2,0.4,0.6,1)
		_NivelPiso ("Altura del piso en unidades (0 = planta baja)", Float) = 0
		_AltoZocalo ("Alto en metros (0 = sin zocalo)", Float) = 0
		_LustreZocalo ("Lustre del zocalo", Range(0,1)) = 0.5
	}
	SubShader
	{
		Tags { "RenderType"="Opaque" }
		LOD 200
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows vertex:vert
		#pragma target 3.0

		sampler2D _MainTex, _BumpMap, _Rugosidad;
		fixed4 _Color, _ColorZocalo;
		float _Metros, _Unidades, _Fuerza, _Lustre, _SoloDibujo, _Medio, _AltoZocalo, _LustreZocalo, _Junta, _NivelPiso;

		struct Input
		{
			float3 worldPos;
			float3 worldNormal;
			INTERNAL_DATA
		};

		void vert (inout appdata_full v)
		{
			// Muchos modelos viejos no traen tangentes: se arman aca.
			float3 lado = abs(v.normal.y) > 0.9 ? float3(1,0,0) : float3(0,1,0);
			v.tangent = float4(normalize(cross(v.normal, lado)), -1);
		}

		void surf (Input IN, inout SurfaceOutputStandard o)
		{
			float3 ejeX = WorldNormalVector(IN, float3(1,0,0));
			float3 ejeY = WorldNormalVector(IN, float3(0,1,0));
			float3 n = normalize(WorldNormalVector(IN, float3(0,0,1)));
			float3 p = IN.worldPos / (_Metros * _Unidades);

			float3 peso = pow(abs(n), 6);
			peso /= peso.x + peso.y + peso.z;

			fixed3 c = tex2D(_MainTex, p.zy).rgb * peso.x + tex2D(_MainTex, p.xz).rgb * peso.y + tex2D(_MainTex, p.xy).rgb * peso.z;
			float rug = tex2D(_Rugosidad, p.zy).g * peso.x + tex2D(_Rugosidad, p.xz).g * peso.y + tex2D(_Rugosidad, p.xy).g * peso.z;

			float3 rx = UnpackScaleNormal(tex2D(_BumpMap, p.zy), _Fuerza);
			float3 ry = UnpackScaleNormal(tex2D(_BumpMap, p.xz), _Fuerza);
			float3 rz = UnpackScaleNormal(tex2D(_BumpMap, p.xy), _Fuerza);
			float3 mundo = normalize(n + float3(0, rx.y, rx.x) * peso.x + float3(ry.x, 0, ry.y) * peso.y + float3(rz.x, rz.y, 0) * peso.z);

			fixed3 pintura = _Color.rgb;
			float lustre = _Lustre;
			float alto = (IN.worldPos.y - _NivelPiso) / _Unidades;
			if (_AltoZocalo > 0 && abs(n.y) < 0.5 && alto > -0.05)
			{
				float borde = fwidth(alto) + 0.002;
				float abajo = 1 - smoothstep(_AltoZocalo - borde, _AltoZocalo + borde, alto);
				float filete = abajo * smoothstep(_AltoZocalo - 0.05 - borde, _AltoZocalo - 0.05 + borde, alto);
				float madera = 1 - smoothstep(0.1 - borde, 0.1 + borde, alto);
				pintura = lerp(pintura, _ColorZocalo.rgb, abajo);
				pintura = lerp(pintura, _ColorZocalo.rgb * 0.35, max(filete, madera));
				lustre = lerp(lustre, _LustreZocalo, abajo);
			}
			if (_Junta > 0 && abs(n.y) > 0.5)
			{
				float2 b = IN.worldPos.xz / (_Unidades * _Junta);
				float2 ancho = fwidth(b);
				float2 lejos = 0.5 - abs(frac(b) - 0.5);
				float2 linea = 1 - smoothstep(0.008, 0.012 + ancho * 1.5, lejos);
				// De lejos las juntas se esfuman para que no titilen.
				linea *= saturate(1.2 - ancho * 4);
				pintura *= 1 - 0.45 * max(linea.x, linea.y);
			}
			fixed3 manchas = dot(c, fixed3(0.3, 0.59, 0.11)) / _Medio;
			o.Albedo = saturate(pintura * lerp(c, manchas, _SoloDibujo));
			o.Smoothness = saturate(lustre * (1.4 - rug));
			o.Metallic = 0;
			o.Normal = normalize(float3(dot(ejeX, mundo), dot(ejeY, mundo), dot(n, mundo)));
		}
		ENDCG
	}
	FallBack "Diffuse"
}
