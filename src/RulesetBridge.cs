using System;
using System.Collections.Generic;
using System.Reflection;
using Duckov.Rules;
using UnityEngine;

namespace DeltaForceDifficulty
{
    /// <summary>
    /// 把配置写入游戏原生的 <c>Duckov.Rules.Ruleset</c>。
    /// Ruleset 的字段是 private，因此统一走反射，避免依赖 internals。
    /// </summary>
    internal class RulesetBridge
    {
        private static readonly string[] FloatFields =
        {
            "damageFactor_ToPlayer",
            "enemyHealthFactor",
            "enemyReactionTimeFactor",
            "enemyAttackTimeSpaceFactor",
            "enemyAttackTimeFactor",
            "recoilMultiplier"
        };

        private static readonly string[] BoolFields =
        {
            "fogOfWar",
            "advancedDebuffMode"
        };

        private readonly ModConfig _cfg;
        private readonly HiddenScore _score;

        private readonly Dictionary<int, float[]> _origFloats = new Dictionary<int, float[]>();
        private readonly Dictionary<int, bool[]> _origBools = new Dictionary<int, bool[]>();
        private readonly Dictionary<int, object> _refs = new Dictionary<int, object>();

        internal string Status = "";
        internal bool Applied;

        public RulesetBridge(ModConfig cfg, HiddenScore score)
        {
            _cfg = cfg;
            _score = score;
        }

        public void Apply()
        {
            Applied = false;
            try
            {
                object mgr = GameRulesManager.Instance;
                if (mgr == null) { Status = T("等待游戏规则管理器…", "Waiting for GameRulesManager…"); return; }

                bool locked = IsRuleLocked();
                if (!locked) EnsureCustomRule(mgr);

                object ruleset = GetCurrent(mgr);
                if (ruleset == null) ruleset = GetOrCreateCustom(mgr);
                if (ruleset == null) { Status = T("未取到 Ruleset", "Ruleset unavailable"); return; }

                CacheOriginals(ruleset);

                float hs = _score != null ? _score.DifficultyFactor : 1f;

                SetFloat(ruleset, "damageFactor_ToPlayer", _cfg.DamageToPlayer * hs);
                SetFloat(ruleset, "enemyHealthFactor", _cfg.EnemyHealth * hs);
                SetFloat(ruleset, "enemyReactionTimeFactor", _cfg.ReactionTime);
                SetFloat(ruleset, "enemyAttackTimeSpaceFactor", _cfg.AttackInterval);
                SetFloat(ruleset, "enemyAttackTimeFactor", _cfg.AttackDuration);
                SetFloat(ruleset, "recoilMultiplier", _cfg.Recoil);
                SetBool(ruleset, "fogOfWar", _cfg.FogOfWar);
                SetBool(ruleset, "advancedDebuffMode", _cfg.AdvancedDebuff);

                TryNotify();

                Applied = true;
                Status = locked
                    ? T("规则：地图锁定（已直接覆盖）", "Rules: map-locked (overridden)")
                    : T("规则：自定义", "Rules: custom");
            }
            catch (Exception e)
            {
                Status = "Ruleset 应用失败: " + e.Message;
                Log.Error("Ruleset 应用失败: " + e);
            }
        }

        public void RestoreOriginals()
        {
            try
            {
                foreach (KeyValuePair<int, object> kv in _refs)
                {
                    object rs = kv.Value;
                    float[] of;
                    bool[] ob;
                    if (_origFloats.TryGetValue(kv.Key, out of))
                    {
                        for (int i = 0; i < FloatFields.Length; i++)
                            SetFieldRaw(rs, FloatFields[i], of[i]);
                    }
                    if (_origBools.TryGetValue(kv.Key, out ob))
                    {
                        for (int i = 0; i < BoolFields.Length; i++)
                            SetFieldRaw(rs, BoolFields[i], ob[i]);
                    }
                }
                TryNotify();
            }
            catch (Exception e) { Log.Error("恢复原规则失败: " + e.Message); }
        }

        // ───────────────────────── 内部 ─────────────────────────

        private static bool IsRuleLocked()
        {
            try
            {
                LevelConfig lc = LevelConfig.Instance;
                return lc != null && lc.LockRule && lc.Rule != null;
            }
            catch { return false; }
        }

        private static void EnsureCustomRule(object mgr)
        {
            try
            {
                PropertyInfo pi = typeof(GameRulesManager).GetProperty("SelectedRuleIndex",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                if (pi == null) return;

                object cur = pi.GetValue(null, null);
                if (cur != null && (int)cur == (int)RuleIndex.Custom) return;

                MethodInfo setter = pi.GetSetMethod(true);
                if (setter != null) setter.Invoke(null, new object[] { RuleIndex.Custom });
            }
            catch (Exception e) { Log.Error("切换自定义规则失败: " + e.Message); }
        }

        private static object GetCurrent(object mgr)
        {
            PropertyInfo pi = typeof(GameRulesManager).GetProperty("Current",
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            return pi == null ? null : pi.GetValue(mgr, null);
        }

        /// <summary>Current 取不到时（例如基地场景），直接取/建管理器里的自定义规则对象。</summary>
        private static object GetOrCreateCustom(object mgr)
        {
            try
            {
                FieldInfo f = typeof(GameRulesManager).GetField("customRuleSet",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (f == null) return null;

                object rs = f.GetValue(mgr);
                if (rs == null)
                {
                    rs = Activator.CreateInstance(typeof(Ruleset));
                    f.SetValue(mgr, rs);
                }
                return rs;
            }
            catch (Exception e)
            {
                Log.Error("创建自定义规则失败: " + e.Message);
                return null;
            }
        }

        private void CacheOriginals(object rs)
        {
            int id = System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(rs);
            if (_origFloats.ContainsKey(id)) return;

            float[] of = new float[FloatFields.Length];
            bool[] ob = new bool[BoolFields.Length];
            for (int i = 0; i < FloatFields.Length; i++) of[i] = GetFloatRaw(rs, FloatFields[i]);
            for (int i = 0; i < BoolFields.Length; i++) ob[i] = GetBoolRaw(rs, BoolFields[i]);

            _origFloats[id] = of;
            _origBools[id] = ob;
            _refs[id] = rs;
        }

        private static float GetFloatRaw(object rs, string name)
        {
            FieldInfo f = FieldOf(rs, name);
            if (f == null) return 1f;
            object v = f.GetValue(rs);
            return v is float ? (float)v : 1f;
        }

        private static bool GetBoolRaw(object rs, string name)
        {
            FieldInfo f = FieldOf(rs, name);
            if (f == null) return false;
            object v = f.GetValue(rs);
            return v is bool && (bool)v;
        }

        private static void SetFloat(object rs, string name, float v)
        {
            if (float.IsNaN(v) || float.IsInfinity(v)) return;
            SetFieldRaw(rs, name, Mathf.Clamp(v, 0.01f, 20f));
        }

        private static void SetBool(object rs, string name, bool v) { SetFieldRaw(rs, name, v); }

        private static void SetFieldRaw(object rs, string name, object v)
        {
            FieldInfo f = FieldOf(rs, name);
            if (f != null) f.SetValue(rs, v);
        }

        private static FieldInfo FieldOf(object rs, string name)
        {
            return rs.GetType().GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        }

        private static void TryNotify()
        {
            try { GameRulesManager.NotifyRuleChanged(); }
            catch (Exception e) { Log.Error("NotifyRuleChanged 失败: " + e.Message); }
        }

        private static string T(string zh, string en)
        {
            return Loc.T(zh, en);
        }
    }
}
