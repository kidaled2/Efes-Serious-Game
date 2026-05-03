Shader "UI/MainMenuSpriteBlur"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _BlurSize ("Blur Size", Range(0, 0.01)) = 0.0025
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            sampler2D _MainTex;
            fixed4 _Color;
            float _BlurSize;

            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.texcoord = v.texcoord;
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 stepUV = float2(_BlurSize, _BlurSize);
                fixed4 color = tex2D(_MainTex, i.texcoord) * 0.24;
                color += tex2D(_MainTex, i.texcoord + float2(stepUV.x, 0)) * 0.12;
                color += tex2D(_MainTex, i.texcoord - float2(stepUV.x, 0)) * 0.12;
                color += tex2D(_MainTex, i.texcoord + float2(0, stepUV.y)) * 0.12;
                color += tex2D(_MainTex, i.texcoord - float2(0, stepUV.y)) * 0.12;
                color += tex2D(_MainTex, i.texcoord + stepUV) * 0.07;
                color += tex2D(_MainTex, i.texcoord - stepUV) * 0.07;
                color += tex2D(_MainTex, i.texcoord + float2(stepUV.x, -stepUV.y)) * 0.07;
                color += tex2D(_MainTex, i.texcoord + float2(-stepUV.x, stepUV.y)) * 0.07;
                return color * i.color;
            }
            ENDCG
        }
    }
}
