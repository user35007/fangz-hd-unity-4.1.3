Shader "AngryBots/Particle/Additive" {
Properties {
 _MainTex ("Base", 2D) = "white" {}
 _TintColor ("TintColor", Color) = (1,1,1,1)
}
SubShader {
 Tags { "QUEUE"="Transparent" "RenderType"="Transparent" }
 Pass {
  Tags { "QUEUE"="Transparent" "RenderType"="Transparent" }
  ZWrite Off
  Cull Off
  Fog { Mode Off }
  Blend One One
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"
  struct appdata_t {
   float4 vertex : POSITION;
   float2 texcoord : TEXCOORD0;
   fixed4 color : COLOR;
  };
  struct v2f {
   float4 vertex : SV_POSITION;
   float2 texcoord : TEXCOORD0;
   fixed4 color : COLOR;
  };
  sampler2D _MainTex;
  float4 _MainTex_ST;
  fixed4 _TintColor;
  v2f vert (appdata_t v) {
   v2f o;
   o.vertex = mul(UNITY_MATRIX_MVP, v.vertex);
   o.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
   o.color = v.color * _TintColor;
   return o;
  }
  fixed4 frag (v2f i) : COLOR {
   return tex2D(_MainTex, i.texcoord) * i.color;
  }
  ENDCG
 }
}
Fallback Off
}
