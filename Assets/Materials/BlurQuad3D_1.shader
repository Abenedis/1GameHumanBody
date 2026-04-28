// ============================================================
//  Custom/BlurQuad3D
//  URP • 3D объект (Quad / Plane) • Mesh Renderer
//
//  ТРЕБОВАНИЯ:
//  1. URP Asset → Rendering → Opaque Texture  ✓ (включить!)
//  2. Создай Material с этим шейдером
//  3. Создай Quad (GameObject → 3D Object → Quad)
//  4. Назначь Material на Quad
//  5. Поставь Quad позади ДНК по оси Z
// ============================================================

Shader "Custom/BlurQuad3D"
{
    Properties
    {
        _BlurRadius ("Радиус размытия", Range(1, 20)) = 6
        _Tint       ("Оттенок (RGBA)",  Color)        = (1, 1, 1, 1)
    }

    SubShader
    {
        Tags
        {
            "Queue"          = "Overlay"
            "RenderType"     = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
        }

        ZWrite Off
        ZTest  Always
        Cull   Off
        Blend  One Zero

        Pass
        {
            Name "BlurQuad3D"

            HLSLPROGRAM
            #pragma vertex   vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _BlurRadius;
                half4 _Tint;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 screenPos  : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);

                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.screenPos  = ComputeScreenPos(OUT.positionCS);
                return OUT;
            }

            #define S(uv, off) \
                SAMPLE_TEXTURE2D_X(_CameraOpaqueTexture, sampler_CameraOpaqueTexture, (uv) + (off))

            half4 frag(Varyings IN) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(IN);

                float2 uv = IN.screenPos.xy / IN.screenPos.w;
                #if UNITY_UV_STARTS_AT_TOP
                    uv.y = 1.0 - uv.y;
                #endif

                float2 px = (1.0 / _ScreenParams.xy) * _BlurRadius;

                const half w0 = 0.403h;
                const half w1 = 0.244h;
                const half w2 = 0.054h;

                half4 c = (half4)0;

                // dy = 0
                c += S(uv, float2(        0,         0)) * (w0 * w0);
                c += S(uv, float2(     px.x,         0)) * (w1 * w0);
                c += S(uv, float2(    -px.x,         0)) * (w1 * w0);
                c += S(uv, float2( 2.0*px.x,         0)) * (w2 * w0);
                c += S(uv, float2(-2.0*px.x,         0)) * (w2 * w0);
                // dy = +1
                c += S(uv, float2(        0,      px.y)) * (w0 * w1);
                c += S(uv, float2(     px.x,      px.y)) * (w1 * w1);
                c += S(uv, float2(    -px.x,      px.y)) * (w1 * w1);
                c += S(uv, float2( 2.0*px.x,      px.y)) * (w2 * w1);
                c += S(uv, float2(-2.0*px.x,      px.y)) * (w2 * w1);
                // dy = -1
                c += S(uv, float2(        0,     -px.y)) * (w0 * w1);
                c += S(uv, float2(     px.x,     -px.y)) * (w1 * w1);
                c += S(uv, float2(    -px.x,     -px.y)) * (w1 * w1);
                c += S(uv, float2( 2.0*px.x,     -px.y)) * (w2 * w1);
                c += S(uv, float2(-2.0*px.x,     -px.y)) * (w2 * w1);
                // dy = +2
                c += S(uv, float2(        0,  2.0*px.y)) * (w0 * w2);
                c += S(uv, float2(     px.x,  2.0*px.y)) * (w1 * w2);
                c += S(uv, float2(    -px.x,  2.0*px.y)) * (w1 * w2);
                c += S(uv, float2( 2.0*px.x,  2.0*px.y)) * (w2 * w2);
                c += S(uv, float2(-2.0*px.x,  2.0*px.y)) * (w2 * w2);
                // dy = -2
                c += S(uv, float2(        0, -2.0*px.y)) * (w0 * w2);
                c += S(uv, float2(     px.x, -2.0*px.y)) * (w1 * w2);
                c += S(uv, float2(    -px.x, -2.0*px.y)) * (w1 * w2);
                c += S(uv, float2( 2.0*px.x, -2.0*px.y)) * (w2 * w2);
                c += S(uv, float2(-2.0*px.x, -2.0*px.y)) * (w2 * w2);

                #undef S

                c.rgb *= _Tint.rgb;
                c.a    = 1.0h;
                return c;
            }
            ENDHLSL
        }
    }

    FallBack Off
}
