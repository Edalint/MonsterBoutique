Shader "MonsterBoutique/G1 UI"
{
 Properties {
  [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
  _Color ("Color", Color) = (1,1,1,1)
  _UIAmount ("Intensidad UI",Range(0,1)) = 0.16
  _UIPixel ("Pixelado UI",Range(0,1)) = 0.25
  _StencilComp ("Stencil Comparison",Float) = 8
  _Stencil ("Stencil ID",Float) = 0
  _StencilOp ("Stencil Operation",Float) = 0
  _StencilWriteMask ("Stencil Write Mask",Float) = 255
  _StencilReadMask ("Stencil Read Mask",Float) = 255
  _ColorMask ("Color Mask",Float) = 15
  [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Alpha Clip",Float) = 0
 }
 SubShader {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "CanUseSpriteAtlas"="True" }
  Stencil {
   Ref [_Stencil]
   Comp [_StencilComp]
   Pass [_StencilOp]
   ReadMask [_StencilReadMask]
   WriteMask [_StencilWriteMask]
  }
  Cull Off ZWrite Off ZTest [unity_GUIZTestMode]
  Blend One OneMinusSrcAlpha
  ColorMask [_ColorMask]
  Pass {
   CGPROGRAM
   #pragma target 3.0
   #pragma vertex UIvert
   #pragma fragment UIfrag
   #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
   #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
   #include "UnityCG.cginc"
   struct App { float4 pos:POSITION; float2 uv:TEXCOORD0; float4 tint:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
   struct Pix { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float4 tint:COLOR; float4 rect:TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO };
   sampler2D _MainTex;
   float4 _Color, _TextureSampleAdd, _ClipRect, _MainTex_ST;
   float _UIAmount, _UIPixel, _UIMaskSoftnessX, _UIMaskSoftnessY;
   Pix UIvert(App a) {
    Pix o;
    UNITY_SETUP_INSTANCE_ID(a);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.pos=UnityObjectToClipPos(a.pos);
    o.uv=TRANSFORM_TEX(a.uv,_MainTex);
    o.tint=a.tint*_Color;
    float2 scale=abs(mul((float2x2)UNITY_MATRIX_P,_ScreenParams.xy));
    float2 size=o.pos.w/max(scale,0.00001);
    float4 rect=clamp(_ClipRect,-1e10,1e10);
    o.rect=float4(2*a.pos.xy-rect.xy-rect.zw,0.25/(0.25*float2(_UIMaskSoftnessX,_UIMaskSoftnessY)+abs(size)));
    return o;
   }
   float4 UIfrag(Pix i):SV_Target {
    float4 c=(tex2D(_MainTex,i.uv)+_TextureSampleAdd)*i.tint;
    float2 tile=floor(i.pos.xy/max(1.0,round(_ScreenParams.y/384.0)));
    float2 b=fmod(tile,2.0);
    float noise=(2*b.x+3*b.y-4*b.x*b.y-1.5)/4.0;
    float3 rgb=max(c.rgb,0.0);
    #ifndef UNITY_COLORSPACE_GAMMA
     rgb=LinearToGammaSpace(rgb);
    #endif
    float luma=dot(rgb,float3(0.2126,0.7152,0.0722));
    float3 toned=rgb*float3(0.91,0.83,0.98)+float3(0.07,0.036,0.16)*(1.0-saturate(luma));
    toned+=float3(0.08,0.025,0.016)*smoothstep(0.52,0.98,luma);
    float3 retro=floor(saturate(toned)*15.0+0.5+noise)/15.0;
    toned+=_UIPixel*(retro-saturate(toned));
    #ifndef UNITY_COLORSPACE_GAMMA
     toned=GammaToLinearSpace(toned);
    #endif
    c.rgb=lerp(c.rgb,toned,_UIAmount);
    #ifdef UNITY_UI_CLIP_RECT
     float2 fade=saturate((_ClipRect.zw-_ClipRect.xy-abs(i.rect.xy))*i.rect.zw);
     c.a*=fade.x*fade.y;
    #endif
    #ifdef UNITY_UI_ALPHACLIP
     clip(c.a-0.001);
    #endif
    c.rgb*=c.a;
    return c;
   }
   ENDCG
  }
 }
}
