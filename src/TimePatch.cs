using System;
using Duckov.PerkTrees;
using HarmonyLib;
using UnityEngine;
namespace InstantPerkTimeFix {
public class ModBehaviour : Duckov.Modding.ModBehaviour {
 Harmony harmony;
 protected override void OnAfterSetup() {
  try {
   harmony=new Harmony("local.duckov.instant-perk-time-fix");
   var prefix=new HarmonyMethod(typeof(TimePatch), nameof(TimePatch.Prefix));
   var finalizer=new HarmonyMethod(typeof(TimePatch), nameof(TimePatch.Finalizer));
   foreach(string name in new[]{"SubmitItemsAndBeginUnlocking","GetRemainingTime","GetProgress01","ConfirmUnlock"}) {
    var method=AccessTools.Method(typeof(Perk),name);
    if(method==null) throw new MissingMethodException(name);
    harmony.Patch(method,prefix:prefix,finalizer:finalizer);
   }
   Debug.LogWarning("[InstantPerkTimeFix] Enabled v0.1.0: perk wait capped at 1 second.");
  } catch(Exception e) {
   harmony?.UnpatchAll("local.duckov.instant-perk-time-fix");
   Debug.LogError("[InstantPerkTimeFix] Installation failed: "+e);
  }
 }
 void OnDestroy() { harmony?.UnpatchAll("local.duckov.instant-perk-time-fix"); }
}
public static class TimePatch {
 public sealed class State {
  public PerkRequirement Requirement;
  public long Original;
 }
 public static void Prefix(Perk __instance, out State __state) {
  __state=null;
  var requirement=__instance.Requirement;
  if(requirement==null || requirement.requireTime<=TimeSpan.TicksPerSecond) return;
  __state=new State{Requirement=requirement,Original=requirement.requireTime};
  requirement.requireTime=TimeSpan.TicksPerSecond;
 }
 // Restore serialized configuration even when the original method throws.
 public static Exception Finalizer(Exception __exception, State __state) {
  if(__state!=null) __state.Requirement.requireTime=__state.Original;
  return __exception;
 }
}
}
