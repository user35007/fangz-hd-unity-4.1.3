Shader "tk2d/BlendVertexColor" {
Properties {
 _MainTex ("Base (RGB) Trans (A)", 2D) = "white" {}
}
SubShader {
 LOD 100
 Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="True" "RenderType"="Transparent" }
 Pass {
  Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="True" "RenderType"="Transparent" }
  ZWrite Off
  Cull Off
  Fog { Mode Off }
  Blend SrcAlpha OneMinusSrcAlpha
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
  v2f vert (appdata_t v) {
   v2f o;
   o.vertex = mul(UNITY_MATRIX_MVP, v.vertex);
   o.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
   o.color = v.color;
   return o;
  }
  fixed4 frag (v2f i) : COLOR {
   return tex2D(_MainTex, i.texcoord) * i.color;
  }
  ENDCG
 }
}
}
