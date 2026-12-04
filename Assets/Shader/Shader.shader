Shader "Depth with color" {
Properties {
 _MainTex ("Base (RGB), Alpha (A)", 2D) = "white" {}
}
SubShader { 
 LOD 100
 Tags { "QUEUE"="Background" "IGNOREPROJECTOR"="True" }
 Pass {
  Tags { "QUEUE"="Background" "IGNOREPROJECTOR"="True" }
  ZTest Less
  Cull Off
  ColorMaterial AmbientAndDiffuse
  SetTexture [_MainTex] { combine texture * primary }
 }
}
}