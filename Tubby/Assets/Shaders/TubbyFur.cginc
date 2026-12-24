// Tubby fur surface effects, layered on Bakery's Standard passes.
// Include TubbyFurObject.cginc before UnityStandardCoreForward.cginc, and this file after it and before Bakery.cginc: it wraps FRAGMENT_SETUP,
// FRAGMENT_SETUP_FWDADD and Emission() so Bakery's own fragment functions run the effects.
#ifndef TUBBY_FUR_INCLUDED
#define TUBBY_FUR_INCLUDED

// TUBBY_FUR_LITE (set by the shader model 2.0 SubShader): older colour map, no near fade, no dead overlay.
// The additive passes use the older colour map too.

sampler2D _ColorMap;
float4 _ColorMap_ST;
float _ColorMapStrength;
float _isRGB;
float _RGBSpeed;

float _CorruptionAmount;
float4 _CorruptionColor;
float _CorruptionRedStrength;
float _CorruptionBlackStrength;
float _CorruptionEdgeWidth;
float4 _CorruptionDirection;

float _NebulaAmount;
float4 _SpaceColor;
float4 _NebulaA;
float4 _NebulaB;
float _NebulaScale;
float _NebulaDrift;
float _StarDensity;
float _StarBrightness;
float _Twinkle;
float _NebulaTint;
float _NebulaBrightness;
float _NebulaFurDetail;
float4 _NebulaRim;
float _NebulaRimPower;

float4 _NYBase;
float _NYBaseGlow;
float _NYFurDetail;
float4 _NYRim;
float4 _NYColorA;
float4 _NYColorB;
float4 _NYColorC;
float4 _NYColorD;
float _NYBurstScale;
float _NYBurstSpeed;
float _NYBurstBrightness;
float _NYPlayerTint;
float4 _NYSparkle;
float _NYSparkleDensity;
float _NYSparkleAmount;
float _NYSparkleBrightness;
sampler2D _NYClearMap;

samplerCUBE _Cubemap;
float _CubeAmount;
float _CubeSmoothness;
float _CubeExposure;
float _CubePlayerTint;
float4 _FresnelCol;
float _FresnelPower;
float _FresnelRGB;

float4 _XmasColorA;
float4 _XmasColorB;
float _XmasStripes;
float _XmasShine;
float4 _XmasLight1;
float4 _XmasLight2;
float4 _XmasLight3;
float4 _XmasLight4;
float _XmasLightAmount;
float _XmasLightSize;
float _XmasLightBright;
float _XmasTwinkle;

float _IceAmount;
float _IceClarity;
float4 _IceTint;
sampler2D _IceCracksTex;
sampler2D _IceNormalTex;
float _IceCracksScale;
float _IceCracksDepth;
float _IceSamples;
float _IceCracksBlur;
float _IceCracksSurface;
float _IceCracksDeep;
float _IceBaseBright;
float _IceCracksBright;
float4 _IceCracksTint;
float _IceNormalStrength;
float _IceSmoothness;
float4 _IceFresnelCol;
float _IceFresnelPower;
float _IceSparkle;
float4 _IceFrostColor;
float _IceFrostAmount;
float _IceFrostScale;
float _IceGlow;

float _isDead;
float _DeadAmount;
sampler2D _DeadOverlay;
float4 _DeadOverlay_ST;

// Set from script for every player: up to 6 wound volumes (world -> wound space) and their settings.
float _GoreWoundCount;
float4x4 _GoreWounds[6];
float4 _GoreWoundInfo[6];

float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;     // x > 0.5: use y (start) / z (end) instead of the material values

#define TUBBY_LUMA float3(0.299, 0.587, 0.114)

static const float kTubbyBayer4[16] = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };

float TubbyBayer(float2 p)
{
    int2 c = (int2)fmod(p, 4.0);
    return kTubbyBayer4[c.x + c.y * 4];
}

// Dave Hoskins' hash without sine.
float TubbyHash13(float3 p3)
{
    p3 = frac(p3 * 0.1031);
    p3 += dot(p3, p3.zyx + 31.32);
    return frac((p3.x + p3.y) * p3.z);
}

float TubbyHash12(float2 p)
{
    float2 q = frac(p * float2(0.1031, 0.1030));
    q += dot(q, q.yx + 33.33);
    return frac((q.x + q.y) * q.x);
}

float2 TubbyHash22(float2 p)
{
    float3 p3 = frac(p.xyx * float3(0.1031, 0.1030, 0.0973));
    p3 += dot(p3, p3.yzx + 33.33);
    return frac((p3.xx + p3.yz) * p3.zy);
}

float3 TubbyHash33(float3 p3)
{
    p3 = frac(p3 * float3(0.1031, 0.1030, 0.0973));
    p3 += dot(p3, p3.yxz + 33.33);
    return frac((p3.xxy + p3.yxx) * p3.zyx);
}

float TubbyNoise2(float2 p, float seed)
{
    float2 i = floor(p);
    float2 f = frac(p);
    float2 u = f * f * (3.0 - 2.0 * f);
    float a = TubbyHash13(float3(i, seed));
    float b = TubbyHash13(float3(i + float2(1, 0), seed));
    float c = TubbyHash13(float3(i + float2(0, 1), seed));
    float d = TubbyHash13(float3(i + float2(1, 1), seed));
    return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
}

float TubbyNoise3(float3 p)
{
    float3 i = floor(p);
    float3 f = frac(p);
    float3 u = f * f * (3.0 - 2.0 * f);
    float a = lerp(TubbyHash13(i), TubbyHash13(i + float3(1, 0, 0)), u.x);
    float b = lerp(TubbyHash13(i + float3(0, 1, 0)), TubbyHash13(i + float3(1, 1, 0)), u.x);
    float c = lerp(TubbyHash13(i + float3(0, 0, 1)), TubbyHash13(i + float3(1, 0, 1)), u.x);
    float d = lerp(TubbyHash13(i + float3(0, 1, 1)), TubbyHash13(i + float3(1, 1, 1)), u.x);
    return lerp(lerp(a, b, u.y), lerp(c, d, u.y), u.z);
}

float TubbyFbm(float3 p)
{
    return TubbyNoise3(p) * 0.5 + TubbyNoise3(p * 2.03 + 11.7) * 0.25 + TubbyNoise3(p * 4.01 + 3.1) * 0.125;
}

float3 TubbyRainbow()
{
    float t = _Time.y * _RGBSpeed;
    return saturate(abs(frac(t + float3(0.0, 0.333, 0.666)) * 6.0 - 3.0) - 1.0);
}

// Tint with its brightest channel scaled to 1.
float3 TubbyHue(float3 tint)
{
    return tint / max(max(tint.r, tint.g), max(tint.b, 0.001));
}

// Position in object axes around the object origin, scaled back to metres by the object's x scale.
float3 TubbyObjectPos(float3 eyeVec, float4x4 objectToWorld, float4x4 worldToObject)
{
    float3 rel = eyeVec - (objectToWorld._m03_m13_m23 - _WorldSpaceCameraPos);
    float scale = length(float3(objectToWorld[0].x, objectToWorld[1].x, objectToWorld[2].x));
    return mul((float3x3)worldToObject, rel) * scale;
}

struct TubbyInput
{
    float2 uv;
    float3 eyeVec;      // unnormalized, camera to fragment
    float3 viewDir;     // normalized eyeVec
    float3 posWorld;
    float3 tex;         // raw _MainTex
    float3 rainbow;
    float3 tint;        // player colour: _Color or the RGB cycle
    float mask;         // colour map luminance: where the player colour goes
};

struct TubbySurface
{
    float3 albedo;
    float3 specColor;
    float smoothness;
    float3 normal;
    float3 emission;
};

void TubbyNearFade(float3 eyeVec, float2 screenPos)
{
#if !defined(NEAR_FADE_OFF)
    bool global = _GrahamNearFade.x > 0.5;
    float fadeStart = global ? _GrahamNearFade.y : _NearFadeStart;
    float fadeEnd = global ? _GrahamNearFade.z : _NearFadeEnd;
    float fade = saturate((length(eyeVec) - fadeEnd) / max(fadeStart - fadeEnd, 0.0001));
    clip(fade - (TubbyBayer(screenPos) * 0.0625 + 0.03125));
#endif
}

void TubbyCorruption(inout TubbySurface o, TubbyInput i)
{
    if (_CorruptionAmount > 0)
    {
        float lum = dot(o.albedo, TUBBY_LUMA);
        float3 objPos = mul(TubbyDrawWorldToObject(), float4(i.posWorld, 1)).xyz;
        float height = dot(objPos, normalize(_CorruptionDirection.xyz)) * 0.5 + 0.5;
        height = lerp(lum, height, 0.5);
        bool corrupted = _CorruptionAmount - TubbyBayer(i.uv * 512.0) * (0.15 / 16.0) >= height;
        float edge = (max(_CorruptionEdgeWidth, 0.001) + _CorruptionAmount) >= height;
        o.albedo = lerp(o.albedo, 0, corrupted * _CorruptionBlackStrength);
        o.emission = corrupted ? 0 : edge * _CorruptionColor.rgb * _CorruptionRedStrength;
    }
}

float TubbyStar(float3 dir, float density, float threshold, float sizeScale, float twinkleTime, out float3 color)
{
    float3 p = dir * density;
    float3 cell = floor(p);
    float3 f = frac(p) - 0.5;
    float h = TubbyHash13(cell);
    float3 jitter = TubbyHash33(cell + 7.7) - 0.5;
    float twinkle = sin(twinkleTime * (h * 2.0 + 1.0) + h * 40.0) * 0.45 + 0.55;
    float size = (frac(h * 13.0) * 0.14 + 0.1) * sizeScale;
    color = lerp(float3(0.7, 0.8, 1.0), float3(1.0, 0.85, 0.7), frac(h * 7.0));
    float star = 1.0 - smoothstep(0.0, size, length(f - jitter * 0.4));
    return (h >= threshold) * twinkle * star * star;
}

void TubbyNebula(inout TubbySurface o, TubbyInput i)
{
    float m = saturate(i.mask * _NebulaAmount);
    float3 emission = 0;
    if (m > 0.001)
    {
        float furLum = dot(i.tex, TUBBY_LUMA);
        float t = _Time.y * _NebulaDrift;
        float3 p = i.viewDir * _NebulaScale + float3(t, t * 0.5, -t);
        float clouds = TubbyFbm(p);
        float colorNoise = TubbyNoise3(i.viewDir * (_NebulaScale * 0.8) + 5.3 - float3(t, 0, t));
        float3 cloudColor = lerp(_NebulaA.rgb, _NebulaB.rgb, smoothstep(0.25, 0.75, colorNoise));
        cloudColor *= smoothstep(0.4, 0.85, clouds / 0.875);

        float twinkleTime = _Time.y * _Twinkle;
        float3 color1, color2;
        float star1 = TubbyStar(i.viewDir, _StarDensity, 0.78, 1.0, twinkleTime, color1);
        float star2 = TubbyStar(i.viewDir, _StarDensity * 0.43, 0.88, 1.2, twinkleTime, color2);
        float3 stars = color1 * star1 + color2 * star2 * 1.5;

        float3 nebula = (cloudColor * 1.6 + _SpaceColor.rgb) + stars * _StarBrightness;
        nebula *= _NebulaBrightness;
        nebula *= lerp(1, TubbyHue(i.tint), _NebulaTint);
        float furDetail = lerp(1, saturate(furLum * 2.2), _NebulaFurDetail);
        float rim = pow(1 - saturate(dot(o.normal, -i.viewDir)), _NebulaRimPower);
        emission = (nebula * furDetail + rim * _NebulaRim.rgb) * m;
    }
    o.albedo *= 1 - m;
    o.specColor *= 1 - m;
    o.smoothness *= 1 - m;
    o.emission = emission;
}

// One layer of firework bursts: one burst per cell, kept clear of UV seams by _NYClearMap.
float3 TubbyFirework(float2 uv, float scale, float2 offset, float3 hue)
{
    float2 p = uv * scale + offset;
    float2 cell = floor(p);
    float alive = TubbyHash12(cell + 91.0) >= 0.3;
    float2 center = (TubbyHash22(cell + 3.7) - 0.5) * 0.2 + 0.5;
    float size;
    if (alive)
    {
        float clearance = tex2Dlod(_NYClearMap, float4((cell + center - offset) / scale, 0, 0)).r;
        size = saturate(clearance * scale * (0.45 / 1.9));
        alive *= size >= 0.2;
    }
    else
    {
        size = 1;
    }
    if (alive < 0.5)
        return 0;

    float seed = TubbyHash12(cell + 17.0);
    float phase = frac(_Time.y * _NYBurstSpeed + seed);
    if (phase > 0.72)
        return 0;

    float expand = 1 - pow(1 - saturate(phase / 0.12), 3);
    float fade = 1 - saturate((phase - 0.22) * 2.0);
    fade *= fade;
    float flash = exp(-phase * 10.0);

    float2 d = (frac(p) - center) / size;
    float r = length(d);
    float angle = atan2(d.y, d.x + 0.00001) / UNITY_TWO_PI + 0.5;

    // 36 long streaks
    float spoke = floor(angle * 36.0 + 0.5);
    float i36 = fmod(spoke, 36.0);
    float rA = TubbyHash12(float2(i36 + 7.0, seed * 53.0));
    float rB = TubbyHash12(float2(i36 + 29.0, seed * 17.0));
    float across = r * abs(angle * 36.0 - spoke - (rB - 0.5) * 0.4);
    float along = max(1 - r / max((rA * 0.12 + 0.07) * expand, 0.001), 0);
    float halfWidth = (along * 0.03 + 0.0025) * 0.5;
    float streak = (1 - smoothstep(halfWidth, halfWidth * 2.0, across * (UNITY_TWO_PI / 36.0))) * pow(along, 0.35);
    streak *= rA >= 0.1;

    // 14 thin trails
    float spoke14 = floor(angle * 14.0 + 0.87);
    float i14 = fmod(spoke14, 14.0);
    float rC = TubbyHash12(float2(i14 + 61.0, seed * 29.0));
    float across14 = r * abs(angle * 14.0 + 0.37 - spoke14) * (UNITY_TWO_PI / 14.0);
    float along14 = max(1 - r / max((rC * 0.2 + 0.14) * expand, 0.001), 0);
    float trail = 1 - smoothstep(0, lerp(0.4, 1.0, along14) * 0.0028, across14);
    trail *= sqrt(along14) * (rC >= 0.3);

    // 9 ring sparks
    float spoke9 = floor(angle * 9.0 + 1.31);
    float i9 = fmod(spoke9, 9.0);
    float rD = TubbyHash12(float2(i9 + 97.0, seed * 71.0));
    float across9 = r * abs(angle * 9.0 + 0.81 - spoke9);
    float inner = rD * 0.1 + 0.06;
    float outer = (rD * 0.1 + 0.16 + rD * 0.12) * expand;
    float ring = smoothstep(inner, inner + 0.03, r) * (1 - smoothstep(outer - 0.05, outer, r));
    ring *= 1 - smoothstep(0, 0.0024, across9 * (UNITY_TWO_PI / 9.0));
    ring *= rD >= 0.4;

    // 20 flying embers
    float spoke20 = floor(angle * 20.0);
    float i20 = fmod(spoke20, 20.0);
    float rE = TubbyHash12(float2(i20 + 83.0, seed * 41.0));
    float emberAngle = ((spoke20 + 0.5) * 0.05 - 0.5) * UNITY_TWO_PI;
    float2 ember = d - (rE * 0.2 + 0.12) * expand * float2(cos(emberAngle), sin(emberAngle));
    float embers = (1 - smoothstep(0, 0.016, length(ember))) * (rE >= 0.45);

    float pick = TubbyHash12(cell + 41.0);
    float3 color = pick > 0.25 ? _NYColorB.rgb : _NYColorA.rgb;
    color = pick > 0.5 ? _NYColorC.rgb : color;
    color = pick > 0.75 ? _NYColorD.rgb : color;
    color = lerp(color, hue, _NYPlayerTint);
    float3 coreColor = lerp(float3(1, 1, 0.96), color, smoothstep(0, 0.21, r));

    float sparks = streak * 2.0 + trail * 1.3;
    sparks = ring * 1.1 + sparks;
    sparks = (embers * 1.4 + sparks) * fade;
    float core = (1 - smoothstep(0.03, 0.05, r)) * (flash * 1.6 + 1.2)
               + exp(-r * r * 400.0) * (1 - smoothstep(0.12, 0.26, r)) * (flash * 1.1 + 0.45);
    float3 c = core * float3(1, 1, 0.96) * (fade * 0.65 + 0.35);
    c = coreColor * sparks + c;
    c += exp(-r * 14.0) * (1 - smoothstep(0.08, 0.2, r)) * color * fade * 0.12;
    c *= 1 - smoothstep(0.3, 0.38, r);
    return c * _NYBurstBrightness;
}

float TubbySparkles(float2 uv)
{
    float2 p = uv * _NYSparkleDensity;
    float2 cell = floor(p);
    float h = TubbyHash12(cell + 5.5);
    float big = 0;
    if (h >= 1 - _NYSparkleAmount)
    {
        float clearance = tex2Dlod(_NYClearMap, float4((cell + 0.5) / _NYSparkleDensity, 0, 0)).r * 0.1;
        if (clearance >= 0.5 / _NYSparkleDensity)
        {
            float2 q = (frac(p) - 0.5) - (TubbyHash22(cell + 9.1) - 0.5) * 0.4;
            float2 bx = 1 - smoothstep(0, float2(0.05, 0.28), abs(q.xy));
            float2 by = 1 - smoothstep(0, float2(0.05, 0.28), abs(q.yx));
            float cross = bx.y * bx.x + by.y * by.x;
            float dotGlow = 1 - smoothstep(0, 0.1, length(q));
            float twinkle = sin(_Time.y * (h * 3.0 + 2.0) + h * 60.0) * 0.5 + 0.5;
            big = (cross * 0.7 + dotGlow) * (twinkle * twinkle);
        }
    }

    float2 p2 = uv * (_NYSparkleDensity * 1.6);
    float2 cell2 = floor(p2);
    float h2 = TubbyHash12(cell2 + 12.3);
    float2 q2 = (frac(p2) - 0.5) - (TubbyHash22(cell2 + 2.2) - 0.5) * 0.5;
    float twinkle2 = sin(_Time.y * (h2 * 5.0 + 3.0) + h2 * 80.0) * 0.5 + 0.5;
    float small = twinkle2 * (1 - smoothstep(0, 0.13, length(q2))) * 0.6;
    return big + (h2 >= 0.86 ? small : 0);
}

void TubbyNewYear(inout TubbySurface o, TubbyInput i)
{
    float m = i.mask;
    float3 suit = 0;
    float3 emission = 0;
    if (m > 0.001)
    {
        float3 hue = TubbyHue(i.tint);
        suit = lerp(1, saturate(dot(i.tex, TUBBY_LUMA) * 2.2), _NYFurDetail) * _NYBase.rgb;
        float scale2 = _NYBurstScale * 1.7;
        float3 bursts = TubbyFirework(i.uv, _NYBurstScale, 0, hue);
        bursts = TubbyFirework(i.uv, scale2, float2(0.37, 0.61), hue) * 0.6 + bursts;
        float3 glow = _NYSparkle.rgb * (TubbySparkles(i.uv) * _NYSparkleBrightness) + bursts;
        glow = suit * _NYBaseGlow + glow;
        glow = _NYRim.rgb * pow(1 - saturate(dot(o.normal, -i.viewDir)), 3) + glow;
        emission = glow * m;
    }
    o.albedo = lerp(o.albedo, suit, m);
    o.emission = emission;
}

void TubbyCubeReflection(inout TubbySurface o, TubbyInput i)
{
    float m = i.mask;
    float3 emission = 0;
    if (m > 0.001)
    {
        float3 r = reflect(i.viewDir, o.normal);
    #if SHADER_TARGET >= 30
        float3 env = texCUBElod(_Cubemap, float4(r, (1 - _CubeSmoothness) * 7.0)).rgb;
    #else
        float3 env = texCUBE(_Cubemap, r).rgb;
    #endif
        env *= exp2(_CubeExposure);
        env *= lerp(1, TubbyHue(i.tint), _CubePlayerTint);
        float fresnel = pow(1 - saturate(dot(o.normal, -i.viewDir)), _FresnelPower);
        float3 fresnelColor = _FresnelRGB > 0.5 ? i.rainbow : _FresnelCol.rgb;
        emission = (env * _CubeAmount + fresnel * fresnelColor) * m;
    }
    float keep = 1 - m * _CubeAmount;
    o.albedo *= keep;
    o.specColor *= keep;
    o.smoothness *= keep;
    o.emission = emission;
}

void TubbyChristmas(inout TubbySurface o, TubbyInput i)
{
    float m = i.mask;
    float3 albedo = 0;
    float3 emission = 0;
    if (m > 0.001)
    {
        float3 p = TubbyObjectPos(i.eyeVec, unity_ObjectToWorld, unity_WorldToObject);
        float s = frac(dot(p, float3(0.52, 0.82, 0.24)) * _XmasStripes);
        float stripe = smoothstep(0.35, 0.45, s) - smoothstep(0.85, 0.95, s);
        float3 candy = lerp(_XmasColorA.rgb, _XmasColorB.rgb, stripe);

        float3 q = p * 14.0;
        float3 cell = floor(q);
        float h = TubbyHash13(cell + 21.0);
        bool lit = h > 1 - _XmasLightAmount;
        float d = length(frac(q) - 0.5 - (TubbyHash33(cell + 5.5) - 0.5) * 0.4);
        float bulb = 1 - smoothstep(_XmasLightSize * 0.4, _XmasLightSize, d);
        float halo = exp(-d * d * 50.0);
        float pick = frac(h * 37.0);
        float3 lightColor = pick > 0.25 ? _XmasLight2.rgb : _XmasLight1.rgb;
        lightColor = pick > 0.5 ? _XmasLight3.rgb : lightColor;
        lightColor = pick > 0.75 ? _XmasLight4.rgb : lightColor;
        float twinkle = sin(_Time.y * _XmasTwinkle * 3.0 + h * 90.0) * 0.5 + 0.5;
        twinkle = lerp(0.3, 1.0, twinkle * twinkle);
        float3 light = (halo * 0.35 + bulb) * lightColor * twinkle * _XmasLightBright * m;
        float3 bulbAlbedo = lerp(candy, lightColor * 0.4, bulb * 0.8);
        albedo = lit ? bulbAlbedo : candy;
        emission = lit ? light : 0;
    }
    o.albedo = lerp(o.albedo, albedo, m);
    o.smoothness = lerp(o.smoothness, _XmasShine, m);
    o.specColor = lerp(o.specColor, 0.25, m * _XmasShine);
    o.emission = emission;
}

void TubbyFrozen(inout TubbySurface o, TubbyInput i)
{
    float3 iceColor = 0;
    float coverage = 0;
    float3 skinTint = 1;
    float3 iceNormal = o.normal;
    float amount = 0;
    float3 emission = 0;
    float iceSmoothness = 0;
    float3 iceSpec = float3(0.08, 0.09, 0.1);
    if (_IceAmount > 0.001)
    {
        float3 n = o.normal;
        float2 uv = i.uv * _IceCracksScale;

        // Tangent frame from screen derivatives (no mesh tangents needed).
        float3 dp1 = ddx(i.eyeVec);
        float3 dp2 = ddy(i.eyeVec);
        float2 duv1 = ddx(uv);
        float2 duv2 = ddy(uv);
        float3 dp2perp = cross(dp2, n);
        float3 dp1perp = cross(n, dp1);
        float3 T = dp2perp * duv1.x + dp1perp * duv2.x;
        float3 B = dp2perp * duv1.y + dp1perp * duv2.y;

        // Parallax direction in UV space, at most 0.3 UV long.
        float det = dot(dp1, dp2perp);
        float2 parallax = abs(det) > 1e-14 ? (_IceCracksDepth / det) * float2(dot(i.viewDir, T), dot(i.viewDir, B)) : 0;
        parallax *= min(0.3 / max(length(parallax), 0.00001), 1);

        float surface = tex2D(_IceCracksTex, uv).r;
        float samples = clamp(_IceSamples, 1, 24);
        int count = (int)samples;
        float2 stepUV = parallax / (float)count;
        float2 offset = 0;
        float deep = 0;
        for (int k = 0; k < 24; k++)
        {
            if (k >= count)
                break;
            offset += stepUV;
            deep += tex2Dlod(_IceCracksTex, float4(i.uv * _IceCracksScale + offset, 0, _IceCracksBlur)).r;
        }
        float cracks = surface * _IceCracksSurface + (deep / (float)count) * _IceCracksDeep;

        float2 bump = UnpackNormalmapRGorAG(tex2D(_IceNormalTex, uv)).xy * _IceNormalStrength;
        float invMax = rsqrt(max(max(dot(T, T), dot(B, B)), 1e-30));
        iceNormal = normalize((T * bump.x + B * bump.y) * invMax + n);

        float frost = 0;
        if (_IceFrostAmount > 0.001)
        {
            float3 p = TubbyObjectPos(i.eyeVec, unity_ObjectToWorld, unity_WorldToObject);
            float up = normalize(mul((float3x3)TubbyDrawWorldToObject(), n)).y;
            float v = up + (TubbyFbm(p * _IceFrostScale) / 0.875 - 0.5) * 0.9;
            float threshold = 1.05 - _IceFrostAmount * 1.4;
            frost = smoothstep(threshold, threshold + 0.2, v);
        }

        float fresnel = pow(1 - saturate(dot(n, -i.viewDir)), _IceFresnelPower);
        float3 ice = min((cracks * _IceCracksBright * _IceCracksTint.rgb + _IceBaseBright) * _IceTint.rgb, 4);
        ice = lerp(ice, _IceFrostColor.rgb, frost);
        coverage = saturate(saturate((1 - _IceClarity) + cracks * 0.5 + fresnel * 0.35 + frost * 0.9) * _IceAmount);
        skinTint = lerp(1, _IceTint.rgb * 1.35, _IceAmount * 0.6);
        iceSmoothness = (1 - frost * 0.45) * _IceSmoothness;

        float sparkle = TubbyHash13(float3(floor(uv * 220.0), 13.0));
        float glint = (sparkle >= 0.975) * pow(sin(_Time.y * 3.5 + sparkle * 90.0) * 0.5 + 0.5, 8);

        emission = (ice * _IceGlow) * coverage + fresnel * _IceFresnelCol.rgb * _IceAmount;
        emission = glint * _IceSparkle * coverage + emission;
        iceColor = ice;
        iceSpec = float3(0.2, 0.22, 0.25);
        amount = _IceAmount;
    }
    o.albedo = lerp(o.albedo * skinTint, iceColor, coverage);
    o.smoothness = lerp(o.smoothness, iceSmoothness, amount);
    o.specColor = lerp(o.specColor, iceSpec, amount);
    o.normal = normalize(lerp(o.normal, iceNormal, amount));
    o.emission = emission;
}

void TubbyDead(inout TubbySurface o, TubbyInput i)
{
    if (_isDead > 0.5)
    {
        float4 overlay = tex2D(_DeadOverlay, TRANSFORM_TEX(i.uv, _DeadOverlay));
        float n = TubbyNoise2(i.uv * 7.0, 0.0) + (TubbyNoise2(i.uv * 41.0, 3.0) - 0.5) * 0.3;
        if (_GoreWoundCount > 0.5)
        {
            float wound = -4;
            for (int w = 0; w < 6; w++)
            {
                if (w < _GoreWoundCount)
                {
                    float3 lp = mul(_GoreWounds[w], float4(i.posWorld, 1)).xyz;
                    float ragged = smoothstep(0.36, 0.6, TubbyNoise3(float3(lp.xz * 9.0, w * 5.3)));
                    lp.y *= lp.y > 0 ? lerp(1, lerp(0.3, 1, ragged), _GoreWoundInfo[w].x) : 1;
                    wound = max(wound, 1 - dot(lp, lp));
                }
            }
            float field = (overlay.a - 0.6) * 0.5 + (n - 0.5) * 0.4;
            field = field * saturate(1.4 - wound * 2) + wound;
            float threshold = 1 - saturate(wound * 0.5 + 1) * _DeadAmount * 0.28;
            float cut = smoothstep(threshold, threshold + 0.04, TubbyNoise2(i.uv * 150.0, 9.0));
            float gash = smoothstep(0.42, 0.48, field);
            float deep = smoothstep(0.55, 1.0, field);
            float m = max(cut, gash);
            o.albedo = lerp(o.albedo, lerp(float3(0.13, 0.005, 0.005), float3(0.035, 0.002, 0.002), deep), m);
            o.specColor = lerp(o.specColor, 0.04, m);
            o.smoothness = lerp(o.smoothness, lerp(0.25, 0.8, deep), m);
            o.emission *= 1 - m;
        }
        else
        {
            float threshold = 1 - _DeadAmount * 1.1;
            float k = smoothstep(threshold, threshold + 0.32, n);
            float coverage = k * overlay.a;
            float blood = smoothstep(0.4, 0.95, coverage);
            float3 bruise = lerp(o.albedo * float3(0.6, 0.14, 0.12), float3(0.3, 0.02, 0.02), 0.5);
            o.albedo = lerp(o.albedo, lerp(bruise, overlay.rgb * 0.7, blood), saturate(coverage * 1.2));
            o.specColor = lerp(o.specColor, float3(0.07, 0.05, 0.05), coverage);
            o.smoothness = lerp(o.smoothness, lerp(0.3, 0.7, blood), coverage);
            o.emission *= 1 - coverage;
        }
    }
}

// Applies the colour map and the material's effect to Standard's fragment data; returns extra emission.
float3 TubbyFurSurface(inout FragmentCommonData s, float4 i_tex, float3 i_eyeVec)
{
    TubbyInput i;
    i.uv = i_tex.xy;
    i.eyeVec = i_eyeVec;
    i.viewDir = normalize(i_eyeVec);
    i.posWorld = s.posWorld;
    i.tex = tex2D(_MainTex, i_tex.xy).rgb;
    i.rainbow = TubbyRainbow();
    i.tint = _isRGB > 0.5 ? i.rainbow : _Color.rgb;
    float3 colorMap = tex2D(_ColorMap, TRANSFORM_TEX(i_tex.xy, _ColorMap)).rgb;
    i.mask = saturate(dot(colorMap, TUBBY_LUMA));

    TubbySurface o;
#if defined(TUBBY_FUR_LITE) || defined(UNITY_PASS_FORWARDADD)
    // Older colour map, kept by the additive passes and SubShader 1: tint only the bright fur.
    float texLum = dot(i.tex, TUBBY_LUMA);
    o.albedo = lerp(s.diffColor, texLum * colorMap * i.tint, smoothstep(0.1, 0.2, texLum) * _ColorMapStrength);
#else
    o.albedo = lerp(i.tex, i.tex * i.tint, i.mask * _ColorMapStrength);
#endif
    o.specColor = s.specColor;
    o.smoothness = s.smoothness;
    o.normal = s.normalWorld;
    o.emission = 0;

#if defined(CORRUPTION_ON)
    TubbyCorruption(o, i);
#elif defined(NEBULA_ON)
    TubbyNebula(o, i);
#elif defined(NEWYEAR_ON)
    TubbyNewYear(o, i);
#elif defined(CUBEREFL_ON)
    TubbyCubeReflection(o, i);
#elif defined(XMAS_ON)
    TubbyChristmas(o, i);
#elif defined(FROZEN_ON)
    TubbyFrozen(o, i);
#endif

#if !defined(TUBBY_FUR_LITE)
    TubbyDead(o, i);
#endif

    s.diffColor = o.albedo;
    s.specColor = o.specColor;
    s.smoothness = o.smoothness;
    s.normalWorld = o.normal;
    return o.emission;
}

#if defined(TUBBY_FUR_LITE)
    #define TUBBY_NEAR_FADE(i)
#else
    #define TUBBY_NEAR_FADE(i) TubbyNearFade(i.eyeVec, i.pos.xy);
#endif

#undef FRAGMENT_SETUP
#define FRAGMENT_SETUP(x) TUBBY_NEAR_FADE(i) \
    FragmentCommonData x = FragmentSetup(i.tex, i.eyeVec.xyz, IN_VIEWDIR4PARALLAX(i), i.tangentToWorldAndPackedData, IN_WORLDPOS(i)); \
    float3 tubbyEmission = TubbyFurSurface(x, i.tex, i.eyeVec.xyz);

#undef FRAGMENT_SETUP_FWDADD
#define FRAGMENT_SETUP_FWDADD(x) TUBBY_NEAR_FADE(i) \
    FragmentCommonData x = FragmentSetup(i.tex, i.eyeVec.xyz, IN_VIEWDIR4PARALLAX_FWDADD(i), i.tangentToWorldAndLightDir, IN_WORLDPOS_FWDADD(i)); \
    TubbyFurSurface(x, i.tex, i.eyeVec.xyz);

// Bakery's forward base adds Emission() once, before fog; the effect's glow goes in with it.
#define Emission(uv) (Emission(uv) + tubbyEmission)

#endif // TUBBY_FUR_INCLUDED
