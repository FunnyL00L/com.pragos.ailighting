Shader "PRAGOS/ProjectedShadow" {
 Properties { _Color ("Color", Color) = (0,0,0,0.5) }
 SubShader { Tags { "Queue"="Transparent" "RenderType"="Transparent" }
 Pass { Tags { "LightMode"="SRPDefaultUnlit" } Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct app { float4 vertex:POSITION; float2 uv:TEXCOORD0; }; struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
 fixed4 _Color;
 v2f vert(app v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.uv;return o;}
 fixed4 frag(v2f i):SV_Target {float r=length((i.uv-.5)*2);return fixed4(_Color.rgb,_Color.a*(1-smoothstep(.45,1,r)));}
 ENDCG
 } } Fallback Off
}
