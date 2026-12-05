Shader "==/Alpha Green" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _Mask ("Mask", 2D) = "white" {}
}
SubShader {
 Tags { "QUEUE"="Transparent" "RenderType"="Transparent" }
 Pass {
  Tags { "QUEUE"="Transparent" "RenderType"="Transparent" }
  ZTest Always
  ZWrite Off
  Cull Off
  Blend SrcAlpha OneMinusSrcAlpha
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"
  struct appdata_t {
   float4 vertex : POSITION;
   float2 texcoord : TEXCOORD0;
  };
  struct v2f {
   float4 vertex : SV_POSITION;
   float2 texcoord : TEXCOORD0;
  };
  sampler2D _MainTex;
  float4 _MainTex_ST;
  sampler2D _Mask;
  v2f vert (appdata_t v) {
   v2f o;
   o.vertex = mul(UNITY_MATRIX_MVP, v.vertex);
   o.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
   return o;
  }
  fixed4 frag (v2f i) : COLOR {
   fixed4 c = tex2D(_MainTex, i.texcoord);
   fixed4 m = tex2D(_Mask, i.texcoord);
   c.a = m.g;
   return c;
  }
  ENDCG
 }
}
Fallback "Diffuse"
}
