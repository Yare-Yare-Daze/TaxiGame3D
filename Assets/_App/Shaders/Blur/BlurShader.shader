Shader "Unlit/Test"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Saturation ("Saturation", Range(1, 5)) = 5
        _BlurAmount ("Blur Amount", Range(0, 0.002)) = 0
        _Visibility ("Visibility", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags
        {
            "RenderType"="Transparent"
            "PreviewType" = "Plane"
            "Queue"="Transparent"
        }

        GrabPass { }

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION0;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 grabPos : TEXCOORD0;
                float4 pos : SV_POSITION;
                float2 uv : TEXTCOORD1;
                float4 color : COLOR0;
            };

            sampler2D _GrabTexture;
            sampler2D _MainTex;
            float4 _MainTex_ST;

            float _Visibility;
            float _BlurAmount;
            float _Saturation;

            v2f vert(appdata v) {
                v2f o;
                o.color = v.color;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.grabPos = ComputeGrabScreenPos(o.pos);
                o.grabPos.xy /= o.grabPos.w;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 backCol = tex2Dproj(_GrabTexture, i.pos);
                fixed4 dispPos = tex2D(_MainTex, i.uv);

                float2 offset = (dispPos.xy * 2 - 1) * dispPos.a;
                offset = mul( unity_ObjectToWorld, offset);

                fixed4 texColor = tex2D(_MainTex, i.uv) * i.color;
	            fixed4 grabColor = tex2D (_GrabTexture, i.grabPos.xy);

                texColor = fixed4(1, 1, 1, texColor.a);

                clip(texColor.a - 0.01);

                fixed s = step(grabColor, 0.5);
	            fixed4 color = s * (2 * grabColor * texColor) +
		        (1 - s) * (1 - 2 * (1 - texColor) * (1 - grabColor));

                //color.a = .25;

	            color = lerp(texColor, color, _Visibility);

                fixed4 top = tex2Dproj(_GrabTexture, i.grabPos - (float4(0, 1, 0, 0) * _BlurAmount));
                fixed4 bottom = tex2Dproj(_GrabTexture, i.grabPos - (float4(0, -1, 0, 0) * _BlurAmount));
                fixed4 right = tex2Dproj(_GrabTexture, i.grabPos - (float4(1, 0, 0, 0) * _BlurAmount));
                fixed4 left = tex2Dproj(_GrabTexture, i.grabPos - (float4(-1, 0, 0, 0) * _BlurAmount));

                fixed4 topLeft = tex2Dproj(_GrabTexture, i.grabPos - (float4(-1, 1, 0, 0) * _BlurAmount));
                fixed4 topRight = tex2Dproj(_GrabTexture, i.grabPos - (float4(1, 1, 0, 0) * _BlurAmount));
                fixed4 bottomLeft = tex2Dproj(_GrabTexture, i.grabPos - (float4(-1, -1, 0, 0) * _BlurAmount));
                fixed4 bottomRight = tex2Dproj(_GrabTexture, i.grabPos - (float4(1, -1, 0, 0) * _BlurAmount));

                return (fixed4(color.xyz * _Saturation, _Visibility) + _Visibility * (top + bottom + right + left + topLeft + topRight + bottomLeft + bottomRight)) / 9;
            }
            ENDCG
        }
    }
}
