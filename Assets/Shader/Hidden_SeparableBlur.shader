Shader "Hidden/SeparableBlur"
{
	Properties
	{
		_MainTex ("Base (RGB), Alpha (A)", 2D) = "white" {}
	}
	SubShader
	{
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
		Pass
		{
			ZTest Always
			ZWrite Off
			Cull Off

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 2.0
			#include "UnityCG.cginc"

			struct appdata
			{
				float4 vertex : POSITION;
				float2 uv : TEXCOORD0;
				fixed4 color : COLOR;
			};

			struct v2f
			{
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				fixed4 color : COLOR;
			};

			sampler2D _MainTex;
			float4 _MainTex_ST;
			float4 _MainTex_TexelSize;
			v2f vert (appdata v)
			{
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.uv;
				o.color = v.color;
				return o;
			}

			fixed4 frag (v2f i) : SV_Target
			{
				float2 t = _MainTex_TexelSize.xy;
				fixed4 c = tex2D(_MainTex, i.uv) * 0.25;
				c += tex2D(_MainTex, i.uv + float2( t.x, 0)) * 0.125;
				c += tex2D(_MainTex, i.uv + float2(-t.x, 0)) * 0.125;
				c += tex2D(_MainTex, i.uv + float2(0,  t.y)) * 0.125;
				c += tex2D(_MainTex, i.uv + float2(0, -t.y)) * 0.125;
				c += tex2D(_MainTex, i.uv + float2( t.x,  t.y)) * 0.0625;
				c += tex2D(_MainTex, i.uv + float2(-t.x,  t.y)) * 0.0625;
				c += tex2D(_MainTex, i.uv + float2( t.x, -t.y)) * 0.0625;
				c += tex2D(_MainTex, i.uv + float2(-t.x, -t.y)) * 0.0625;
				return c;
			}

			ENDCG
		}
	}
}
