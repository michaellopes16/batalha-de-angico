Shader "Anjico/ChapeuDaEsperanca" {
 Properties {[PerRendererData]_MainTex("Sprite",2D)="white"{} _Color("Color",Color)=(1,1,1,1) _HatRect("Hat bounds",Vector)=(0,0,0,0) [HideInInspector]_RendererColor("Renderer color",Color)=(1,1,1,1) [HideInInspector]_Flip("Flip",Vector)=(1,1,1,1)}
 SubShader {Tags {"Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline"} Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass {Tags {"LightMode"="Universal2D"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);float4 _Color,_HatRect,_RendererColor;float2 _Flip;
 struct A {float4 pos:POSITION;float2 uv:TEXCOORD0;float4 col:COLOR;};struct V {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 col:COLOR;};
 V vert(A i){V o;i.pos.xy*=_Flip;o.pos=TransformObjectToHClip(i.pos.xyz);o.uv=i.uv;o.col=i.col*_Color*_RendererColor;return o;}
 half4 frag(V i):SV_Target {half4 c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv);bool inside=i.uv.x>=_HatRect.x&&i.uv.y>=_HatRect.y&&i.uv.x<=_HatRect.z&&i.uv.y<=_HatRect.w;bool leather=c.r>c.g*1.25&&c.g>c.b*1.25&&c.g>c.r*.25&&c.b<c.r*.65;if(inside&&leather)c.rgb=lerp(c.rgb,half3(min(1,c.r*1.18),c.r*.84,c.g*.42),.9);return c*i.col;}
 ENDHLSL
 }
 }
}
