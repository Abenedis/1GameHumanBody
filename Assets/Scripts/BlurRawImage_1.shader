// ============================================================
//  Custom/BlurRawImage
//  URP • Screen Space – Overlay Canvas • RawImage
//
//  ТРЕБОВАНИЯ:
//  1. URP Asset → Rendering → Opaque Texture  ✓ (включить!)
//  2. Создай Material с этим шейдером
//  3. Назначь Material на компонент RawImage
//     (поле Material, НЕ поле Texture — оставь Texture пустым)
// ============================================================

Shader "Custom/BlurRawImage"
{
    Properties
    {
        // RawImage внутри Unity обязательно ищет _MainTex —
        // объявляем, чтобы не было варнингов, но не используем.
        _MainTex    ("(не используется)", 2D)         = "white" {}

        _BlurRadius ("Радиус размытия",  Range(1, 20)) = 6
    }

    SubShader
    {
        Tags
        {
            "Queue"           = "Transparent"
            "RenderType"      = "Transparent"
            "RenderPipeline"  = "UniversalPipeline"
            "IgnoreProjector" = "True"
        }

        ZWrite    Off
        ZTest     Always
        Cull      Off
        Blend     One Zero

        Pass
        {
            Name "GaussBlur_ScreenOverlay"

            HLSLPROGRAM
            #pragma vertex   vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float  _BlurRadius;
                float4 _MainTex_ST;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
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

                // Screen UV с правильным flip для Metal / Vulkan / D3D12
                float2 uv = IN.screenPos.xy / IN.screenPos.w;
                #if UNITY_UV_STARTS_AT_TOP
                    uv.y = 1.0 - uv.y;
                #endif

                // Размер одного пикселя в UV
                float2 px = (1.0 / _ScreenParams.xy) * _BlurRadius;

                // 5x5 Gaussian: веса [w2, w1, w0, w1, w2]
                const half w0 = 0.403h;
                const half w1 = 0.244h;
                const half w2 = 0.054h;

                half4 c = (half4)0;

                // dy = 0
                c += S(uv, float2(         0,          0)) * (w0 * w0);
                c += S(uv, float2(      px.x,          0)) * (w1 * w0);
                c += S(uv, float2(     -px.x,          0)) * (w1 * w0);
                c += S(uv, float2(  2.0*px.x,          0)) * (w2 * w0);
                c += S(uv, float2( -2.0*px.x,          0)) * (w2 * w0);
                // dy = +1
                c += S(uv, float2(         0,       px.y)) * (w0 * w1);
                c += S(uv, float2(      px.x,       px.y)) * (w1 * w1);
                c += S(uv, float2(     -px.x,       px.y)) * (w1 * w1);
                c += S(uv, float2(  2.0*px.x,       px.y)) * (w2 * w1);
                c += S(uv, float2( -2.0*px.x,       px.y)) * (w2 * w1);
                // dy = -1
                c += S(uv, float2(         0,      -px.y)) * (w0 * w1);
                c += S(uv, float2(      px.x,      -px.y)) * (w1 * w1);
                c += S(uv, float2(     -px.x,      -px.y)) * (w1 * w1);
                c += S(uv, float2(  2.0*px.x,      -px.y)) * (w2 * w1);
                c += S(uv, float2( -2.0*px.x,      -px.y)) * (w2 * w1);
                // dy = +2
                c += S(uv, float2(         0,  2.0*px.y)) * (w0 * w2);
                c += S(uv, float2(      px.x,  2.0*px.y)) * (w1 * w2);
                c += S(uv, float2(     -px.x,  2.0*px.y)) * (w1 * w2);
                c += S(uv, float2(  2.0*px.x,  2.0*px.y)) * (w2 * w2);
                c += S(uv, float2( -2.0*px.x,  2.0*px.y)) * (w2 * w2);
                // dy = -2
                c += S(uv, float2(         0, -2.0*px.y)) * (w0 * w2);
                c += S(uv, float2(      px.x, -2.0*px.y)) * (w1 * w2);
                c += S(uv, float2(     -px.x, -2.0*px.y)) * (w1 * w2);
                c += S(uv, float2(  2.0*px.x, -2.0*px.y)) * (w2 * w2);
                c += S(uv, float2( -2.0*px.x, -2.0*px.y)) * (w2 * w2);

                #undef S

                c.a = 1.0h;
                return c;
            }
            ENDHLSL
        }
    }

    FallBack Off
}
