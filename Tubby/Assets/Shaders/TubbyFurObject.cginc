// The per-draw world-to-object matrix, read before UnityCG's instancing macros replace it. Include ahead of
// UnityStandardCoreForward.cginc. Under INSTANCING_ON the game's shader reads this global, not the instanced
// matrix, for the corruption height and the frost's up direction; everything else uses the instanced ones.
#ifndef TUBBY_FUR_OBJECT_INCLUDED
#define TUBBY_FUR_OBJECT_INCLUDED

#include "UnityShaderVariables.cginc"

float4x4 TubbyDrawWorldToObject() { return unity_WorldToObject; }

#endif // TUBBY_FUR_OBJECT_INCLUDED
