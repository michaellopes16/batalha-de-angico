Shader "Caju/Plataforma Sem Emendas"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        [HideInInspector] _PlatformWidth ("Width", Float) = 6.72
        [HideInInspector] _PixelsPerUnit ("PPU", Float) = 100
        [HideInInspector] _TextureWidth ("Texture Width", Float) = 672
        [HideInInspector] _TilePixels ("Tile Pixels", Float) = 224
        [HideInInspector] _BlendPixels ("Blend Pixels", Float) = 32
    }

    CGINCLUDE
    #include "UnityCG.cginc"
    sampler2D _MainTex;
    fixed4 _Color;
    float _PlatformWidth, _PixelsPerUnit, _TextureWidth, _TilePixels, _BlendPixels;
    struct appdata
    {
        float4 vertex : POSITION;
        float2 uv : TEXCOORD0;
        fixed4 color : COLOR;
    };
    struct v2f
    {
        float4 vertex : SV_POSITION;
        float2 uv : TEXCOORD0;
        float localX : TEXCOORD1;
        fixed4 color : COLOR;
    };
    v2f vert(appdata v)
    {
        v2f o;
        o.vertex = UnityObjectToClipPos(v.vertex);
        o.uv = v.uv;
        o.localX = v.vertex.x;
        o.color = v.color * _Color;
        return o;
    }
    fixed4 samplePixel(float pixelX, float y)
    {
        float u = clamp(pixelX / _TextureWidth, 0.5 / _TextureWidth, 1.0 - 0.5 / _TextureWidth);
        return tex2D(_MainTex, float2(u, y));
    }
    fixed4 repeatCenter(float q, float y)
    {
        float core = _TilePixels;
        float blend = min(_BlendPixels, core * 0.25);
        if (q < blend) return samplePixel(core + q, y);
        float period = core - blend;
        float phase = fmod(max(0.0, q - blend), period);
        fixed4 a = samplePixel(core + blend + phase, y);
        if (phase < period - blend) return a;
        float offset = phase - (period - blend);
        fixed4 b = samplePixel(core + offset, y);
        return lerp(a, b, smoothstep(0.0, blend, offset));
    }
    fixed4 frag(v2f i) : SV_Target
    {
        float pixels = max(2.0 * _TilePixels + 1.0, _PlatformWidth * _PixelsPerUnit);
        float x = (i.localX + _PlatformWidth * 0.5) * _PixelsPerUnit;
        float core = _TilePixels;
        float centerLength = pixels - 2.0 * core;
        fixed4 color;
        if (x < core) color = samplePixel(x, i.uv.y);
        else if (x >= pixels - core) color = samplePixel(2.0 * core + x - (pixels - core), i.uv.y);
        else
        {
            float q = x - core;
            if (centerLength <= core + 0.001)
                color = samplePixel(core + q * core / centerLength, i.uv.y);
            else
            {
                color = repeatCenter(q, i.uv.y);
                float blend = min(_BlendPixels, core * 0.25);
                float tailStart = centerLength - blend;
                if (q > tailStart)
                {
                    float offset = q - tailStart;
                    fixed4 tail = samplePixel(2.0 * core - blend + offset, i.uv.y);
                    color = lerp(color, tail, smoothstep(0.0, blend, offset));
                }
            }
        }
        return color * i.color;
    }
    ENDCG

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="False" "DisableBatching"="True" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            Tags { "LightMode"="Universal2D" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            ENDCG
        }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            ENDCG
        }
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="False" "DisableBatching"="True" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            ENDCG
        }
    }
    Fallback "Sprites/Default"
}
