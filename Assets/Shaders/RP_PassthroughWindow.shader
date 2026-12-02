// Reality Patch: passthrough window for the puzzle pieces (URP, Meta Quest passthrough as an underlay).
//
// A piece drawn with this shader shows the real room instead of whatever virtual thing is behind it.
// It does that by writing transparent black into the eye buffer: the headset fills transparent pixels
// with the camera feed. It writes depth like any solid object, so hands and objects in front still cover it.
//
// _Loose = 1  a piece in the hand: a faint veil and a thin edge light so the player can see it.
// _Loose = 0  a placed piece: nothing but the room, so neighbouring pieces merge into one window.
// The edge light reads the mesh's vertex colour (red): 1 on the silhouette and sides, 0 inside the front face.
Shader "RealityPatch/PassthroughWindow"
{
    Properties
    {
        _Loose ("Loose (1 in the hand, 0 placed)", Range(0, 1)) = 1
        _Veil ("Veil strength", Range(0, 1)) = 0.14
        _VeilColor ("Veil colour", Color) = (1, 1, 1, 1)
        _Edge ("Edge light strength", Range(0, 1)) = 0.85
        _EdgeColor ("Edge light colour", Color) = (1, 1, 1, 1)
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry+10" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _VeilColor;
            half4 _EdgeColor;
            half _Loose;
            half _Veil;
            half _Edge;
        CBUFFER_END

        struct Attributes
        {
            float4 positionOS : POSITION;
            half4 color : COLOR;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            half edge : TEXCOORD0;
            UNITY_VERTEX_INPUT_INSTANCE_ID
            UNITY_VERTEX_OUTPUT_STEREO
        };

        Varyings Vert(Attributes input)
        {
            Varyings output = (Varyings)0;
            UNITY_SETUP_INSTANCE_ID(input);
            UNITY_TRANSFER_INSTANCE_ID(input, output);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
            output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
            output.edge = input.color.r;
            return output;
        }
        ENDHLSL

        Pass
        {
            Name "Window"

            Blend Off
            ZWrite On
            ZTest LEqual
            Cull Back

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                half veil = _Veil * _Loose;
                half edge = smoothstep(0.3, 1.0, input.edge) * _Edge * _Loose;

                // Premultiplied result of: camera feed, then the veil over it, then the edge light over that.
                // Alpha is how much of the camera feed is hidden. With _Loose = 0 this is (0, 0, 0, 0): the room only.
                half3 rgb = _EdgeColor.rgb * edge + _VeilColor.rgb * veil * (1.0 - edge);
                half alpha = edge + veil * (1.0 - edge);
                return half4(rgb, alpha);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }

            ZWrite On
            ColorMask R
            Cull Back

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex Vert
            #pragma fragment FragDepth
            #pragma multi_compile_instancing

            half4 FragDepth(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                return input.positionCS.z;
            }
            ENDHLSL
        }
    }

    FallBack Off
}
