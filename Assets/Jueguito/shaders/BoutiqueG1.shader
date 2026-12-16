Shader "MonsterBoutique/Boutique G1"
{
 Properties {
  _Mix ("Intensidad",Range(0,1)) = 0.88
  _Plum ("Sombras violetas",Range(0,2)) = 1
  _Sat ("Color",Range(0,2)) = 1.18
  _Ink ("Contorno ciruela",Range(0,1)) = 0.46
  _Width ("Grosor a 1080p",Range(0.5,4)) = 1.4
  _Rim ("Luz de borde",Range(0,1)) = 0.37
  _Silk ("Brillo satinado",Range(0,1)) = 0.32
  _SculptG1 ("Contraste de sombras",Range(0,1)) = 0.75
  _FeatherG1 ("Suavidad de sombras",Range(0,1)) = 0.48
  _ShadowG1 ("Sombras G1",Range(0,1)) = 0.62
  _FoldG1 ("Sombras de contacto",Range(0,1)) = 0.4
  _BackDS ("DS - Fondo",Range(0,1)) = 0.53
  _FrontDS ("DS - Primer plano",Range(0,1)) = 0.10
  _StartDS ("Inicio del fondo (unidades)",Range(0.1,30)) = 4
  _SoftG1 ("Suavizar reflejos",Range(0,1)) = 0.72
  _NightDS ("Azul noche del fondo",Range(0,1)) = 0.44
  _Corners ("Vineta",Range(0,1)) = 0.23
 }
 SubShader {
  Tags { "RenderPipeline"="UniversalPipeline" }
  Pass {
   Name "BoutiqueG1"
   ZTest Always ZWrite Off Cull Off
   HLSLPROGRAM
   #pragma target 3.5
   #pragma vertex Vert
   #pragma fragment BoutiqueFrag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
   CBUFFER_START(UnityPerMaterial)
   float _Mix, _Plum, _Sat, _Ink, _Width, _Rim, _Silk, _Corners;
   float _ShadowG1, _FoldG1, _BackDS, _FrontDS;
   float _StartDS, _SoftG1, _NightDS;
   float _SculptG1, _FeatherG1;
   CBUFFER_END
   float GetZBoutique(float2 uv) {
    float z=SampleSceneDepth(saturate(uv));
    if(unity_OrthoParams.w>0.5) {
     #if UNITY_REVERSED_Z
      z=1-z;
     #endif
     return lerp(_ProjectionParams.y,_ProjectionParams.z,z);
    }
    return LinearEyeDepth(z,_ZBufferParams);
   }
   float3 BloomG1(float2 uv) {
    float3 c=SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,uv).rgb;
    #if defined(UNITY_COLORSPACE_GAMMA)
     c=SRGBToLinear(c);
    #endif
    return saturate(c-0.38);
   }
   // Use the less discontinuous side so silhouettes do not shade the background.
   float G1Slope(float a,float b) {
    return abs(a)<abs(b) ? a : -b;
   }
   float4 BoutiqueFrag(Varyings input):SV_Target {
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
    float2 uv=input.texcoord;
    float4 src=SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,uv);
    if(_Mix<=0) return src;
    float2 st=GetNormalizedScreenSpaceUV(input.positionCS);
    float2 px=rcp(_ScaledScreenParams.xy);
    float2 d=px*max(1.0,_Width*_ScaledScreenParams.y/1080.0);
    float z=GetZBoutique(st);
    float4 diff=(float4(GetZBoutique(st+float2(d.x,0)),GetZBoutique(st-float2(d.x,0)),
                        GetZBoutique(st+float2(0,d.y)),GetZBoutique(st-float2(0,d.y)))-z)/max(0.01,z);
    float4 edge=smoothstep(0.025,0.115,diff);
    float4 outside=smoothstep(0.025,0.115,-diff);
    float ink=max(max(outside.x,outside.y),max(outside.z,outside.w));
    // Fade into a handheld-style background in camera space, independent of screen position.
    float farMix=smoothstep(_StartDS,_StartDS+max(1.0,0.68*_StartDS),z);
    float dsBack = farMix * _BackDS;
    float dsFront = (1.0 - farMix) * _FrontDS;
    float2 grid=float2(192.0*_ScaledScreenParams.x/_ScaledScreenParams.y,192.0);
    float2 snapped=(floor(st*grid)+0.5)/grid;
    float2 deltaUV=(snapped-st)*_BlitScaleBias.xy;
    float3 pixelDS=SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,uv+deltaUV).rgb;
    float dz=abs(GetZBoutique(snapped)-z)/max(0.01,z);
    float safeDS=(1.0-smoothstep(0.008,0.045,dz))*(1.0-ink);
    // Finer grid for close objects. Protect small high-contrast details.
    float2 fineGrid=grid*2.0;
    float2 fineUV=(floor(st*fineGrid)+0.5)/fineGrid;
    float2 fineOffset=(fineUV-st)*_BlitScaleBias.xy;
    float3 fineDS=SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,uv+fineOffset).rgb;
    float3 detailDS=abs(src.rgb-fineDS);
    float keepDS=1.0-smoothstep(0.055,0.28,max(detailDS.r,max(detailDS.g,detailDS.b)));
    float3 c=max(src.rgb+safeDS*(dsBack*(pixelDS-src.rgb)+dsFront*keepDS*(fineDS-src.rgb)),0.0);
    #if !defined(UNITY_COLORSPACE_GAMMA)
     c=LinearToSRGB(c);
    #endif
    float y=dot(c,float3(0.2126,0.7152,0.0722));
    float neutral=1-smoothstep(0.10,0.52,max(c.r,max(c.g,c.b))-min(c.r,min(c.g,c.b)));
    float low=1-smoothstep(0.15,0.87,y);
    float mid=smoothstep(0.01,0.36,y)*(1-smoothstep(0.57,0.98,y));
    float3 col=lerp(y.xxx,c,1+(_Sat-1)*(0.22+0.54*neutral));
    // Keep dark hair readable and protect the hue of saturated fabrics.
    col+=float3(0.010,0.014,0.020)*low*neutral;
    col+=(smoothstep(0.0,1.0,y)-saturate(y))*0.085;
    col+=_Plum*(0.32+0.68*neutral)*(float3(0.018,0.021,0.058)*low+float3(0.015,0.000,0.019)*mid);
    col+=float3(0.009,0.013,0.016)*smoothstep(0.55,0.95,y)*neutral;
    // Estimate a view-space slope from linear eye depth. Key light above left.
    float2 slope=float2(G1Slope(diff.x,diff.y),G1Slope(diff.z,diff.w));
    #if UNITY_UV_STARTS_AT_TOP
     slope.y=-slope.y;
    #endif
    float2 proj=abs(float2(UNITY_MATRIX_P._m00,UNITY_MATRIX_P._m11));
    slope*=proj*lerp(1.0,z,unity_OrthoParams.w)/(2.0*d);
    float3 nG1=normalize(float3(clamp(slope,-12.0,12.0),1.0));
    float lightG1=dot(nG1,normalize(float3(-0.45,0.64,0.70)));
    float shade=1.0-smoothstep(0.19,0.53,lightG1);
    float deep=1.0-smoothstep(-0.29,0.04,lightG1);
    float geo=1.0-smoothstep(0.98,0.999,z/_ProjectionParams.z);
    float mask=geo*(1.0-smoothstep(0.68,0.98,y))*smoothstep(0.012,0.16,y);
    // Continuous falloff with a broad cool shadow and a softer penumbra.
    float softWidthG1=lerp(0.095,0.38,_FeatherG1);
    float shapedG1=1.0-smoothstep(0.43-softWidthG1,0.43+softWidthG1,lightG1);
    float ambientG1=1.0-smoothstep(0.22,0.65,y);
    float weightG1=lerp(0.66*shade+0.34*deep,
                        0.76*shapedG1+0.24*deep,_SculptG1);
    float plum=mask*_ShadowG1*weightG1;
    float3 shadowTintG1=lerp(float3(0.66,0.68,0.83),float3(0.37,0.34,0.58),_SculptG1);
    float3 bounceG1=lerp(float3(0.012,0.016,0.034),float3(0.012,0.009,0.028),_SculptG1);
    col=lerp(col,col*shadowTintG1+bounceG1,plum);
    // Keep dark hair readable. Follow shadows already present in the camera color.
    float shapeMaskG1=_SculptG1*_ShadowG1*geo*smoothstep(0.065,0.26,y);
    col*=1.0-shapeMaskG1*ambientG1*float3(0.24,0.25,0.16);
    float band=0.16+0.23*smoothstep(0.18,0.31,y)+0.23*smoothstep(0.41,0.57,y)
              +0.21*smoothstep(0.65,0.80,y)+0.17*smoothstep(0.84,1.0,y);
    col+=clamp(band-y,-0.10,0.10)*mask*_ShadowG1*(0.25+0.31*farMix)*(1.0-_SculptG1);
    // Suppress unrelated foreground objects using a relative depth cutoff.
    float2 rG1=px*clamp(_ScaledScreenParams.y/160.0,3.0,10.0);
    float4 nearG1=(z-float4(GetZBoutique(st+float2(rG1.x,0)),GetZBoutique(st-float2(rG1.x,0)),
                         GetZBoutique(st+float2(0,rG1.y)),GetZBoutique(st-float2(0,rG1.y))))/max(z,0.01);
    float4 occ=smoothstep(0.003,0.024,nearG1)*(1.0-smoothstep(0.05,0.14,nearG1));
    float crease=saturate(dot(occ,float4(0.32,0.32,0.32,0.32)));
    col*=1.0-geo*_FoldG1*crease*(1.0+0.32*_SculptG1*mask)*float3(0.51,0.55,0.37);
    float2 h=px*max(2.0,4*_ScaledScreenParams.y/1080.0)*_BlitScaleBias.xy;
    float3 glow=(BloomG1(uv+h)+BloomG1(uv-h)+BloomG1(uv+float2(h.x,-h.y))+BloomG1(uv+float2(-h.x,h.y)))*0.25;
    // Gentle highlight shoulder. Local peaks receive more attenuation than broad whites.
    float3 localGlow=glow*float3(0.25,0.29,0.35);
    col+=_Silk*localGlow*(1.0-smoothstep(0.48,0.95,y));
    float spec=smoothstep(0.48,0.98,y)*neutral;
    float peak=saturate(1.0-dot(glow,float3(0.4,1.3,0.3)));
    col*=1.0-_SoftG1*spec*(0.095+0.17*peak);
    float night=farMix*_NightDS;
    float3 distant=lerp(col,y.xxx,0.19);
    distant*=float3(0.69,0.79,0.92);
    distant+=float3(0.009,0.034,0.080)*low+float3(0.036,0.009,0.031)*mid;
    col=lerp(col,distant,night);
    col=lerp(col,float3(0.051,0.042,0.102),_Ink*ink*0.83);
    col+=_Rim*(1-0.72*saturate(y))*(max(edge.y,0.8*edge.z)*float3(0.39,0.54,0.65)+max(edge.x,0.22*edge.w)*float3(0.27,0.42,0.61));
    float2 p=st*2-1;
    col*=1-_Corners*smoothstep(0.31,1.96,dot(p,p))*float3(0.86,0.84,0.62);
    // Faint 5-bit palette and fixed ordered dither. No resolution change.
    float2 cell=fmod(floor(st*grid),2.0);
    float threshold=(cell.x*2.0+cell.y*3.0-4.0*cell.x*cell.y+0.5)*0.25;
    float3 palette=floor(saturate(col)*31.0+threshold)/31.0;
    float3 finePalette=floor(saturate(col)*31.0+0.5)/31.0;
    col+=dsBack*(palette-saturate(col))+dsFront*(finePalette-saturate(col));
    col=max(col,0.0);
    #if !defined(UNITY_COLORSPACE_GAMMA)
     col=SRGBToLinear(col);
    #endif
    return float4(lerp(src.rgb,col,_Mix),src.a);
   }
   ENDHLSL
  }
 }
 Fallback Off
}
