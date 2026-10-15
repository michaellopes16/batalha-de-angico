Shader "Anjico/Sprite3DDepth" {
 Properties {[PerRendererData]_MainTex("Sprite",2D)="white"{} _Color("Color",Color)=(1,1,1,1) [HideInInspector]_RendererColor("Renderer color",Color)=(1,1,1,1) [HideInInspector]_Flip("Flip",Vector)=(1,1,1,1)}
 SubShader {Tags {"Queue"="AlphaTest+5" "RenderType"="TransparentCutout" "RenderPipeline"="UniversalPipeline"} Cull Off ZWrite On ZTest LEqual Blend SrcAlpha OneMinusSrcAlpha
 Pass {Tags {"LightMode"="SRPDefaultUnlit"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);float4 _Color,_RendererColor;float2 _Flip;
 struct A {float4 pos:POSITION;float2 uv:TEXCOORD0;float4 col:COLOR;};struct V {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 col:COLOR;};
 V vert(A i){V o;i.pos.xy*=_Flip;o.pos=TransformObjectToHClip(i.pos.xyz);o.uv=i.uv;o.col=i.col*_Color*_RendererColor;return o;}
 half4 frag(V i):SV_Target {half4 c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv)*i.col;clip(c.a-.08);return c;}
 ENDHLSL
 }
 }
}
