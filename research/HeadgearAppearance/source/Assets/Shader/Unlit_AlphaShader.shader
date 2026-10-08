Shader "Unlit/AlphaShader" {
	Properties {
		_MainTex ("Texture", 2D) = "white" {}
		_AlphaCut ("Alpha cut", Float) = 0.5
	}
	SubShader {
		// 修复天波照壁遮挡: 角色与场景 Sprite 同队列 Transparent，通过 TransparencySortAxis(Z) 排序
		// 原 Geometry+ZWrite 导致 3000 的 Sprite 恒盖 2000 的角色（南侧本应角色在前却被照壁盖住）
		// 透明队列下相同 order(0) 时按 Z 距离排序，角色南侧(Z小)距离小渲染在后(在前)正确；北侧被遮挡正确
		// 遗留: 柱子 order=1 恒盖角色(0) 仍存在，需动态 order 或改静态 order 为 0 另案修复
		Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
		Cull Off
		Lighting Off
		ZWrite On
		Blend SrcAlpha OneMinusSrcAlpha
		ZTest LEqual
		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_ST;
			fixed _AlphaCut;
			struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
			struct v2f { float2 uv : TEXCOORD0; float4 vertex : SV_POSITION; };
			v2f vert(appdata v) { v2f o; o.vertex = UnityObjectToClipPos(v.vertex); o.uv = TRANSFORM_TEX(v.uv, _MainTex); return o; }
			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 c = tex2D(_MainTex, i.uv);
				clip(c.a - _AlphaCut);
				return c;
			}
			ENDCG
		}
	}
}
