using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DeltaForceDifficulty
{
    /// <summary>
    /// 逃离鸭科夫 - 三角洲机密/绝密难度 (v2.0)
    /// 原生 Mod（Duckov.Modding.ModBehaviour），无需 BepInEx。
    /// 注意：游戏按 "&lt;Mod名&gt;.ModBehaviour" 查找入口类，类名必须是 ModBehaviour。
    /// </summary>
    public class ModBehaviour : Duckov.Modding.ModBehaviour
    {
        public const string ModVersion = "2.0.0";

        public static ModBehaviour Instance { get; private set; }

        internal ModConfig Config;
        internal MenuWindow Menu;
        internal RulesetBridge Rules;
        internal LootBridge Loot;
        internal HiddenScore Score;

        private bool _ready;
        private bool _appliedOnce;
        private float _retryTimer;
        private float _diagTimer;
        private bool _diagDone;

        // ───────────────────────────── 生命周期 ─────────────────────────────

        protected override void OnAfterSetup()
        {
            Instance = this;
            try
            {
                string dir = null;
                try { dir = info.path; } catch { }

                Config = ModConfig.Load(dir);
                Loc.En = string.Equals(Config.Language, "en", StringComparison.OrdinalIgnoreCase);
                Score = new HiddenScore(Config);
                Rules = new RulesetBridge(Config, Score);
                Loot = new LootBridge(Config, Score);
                Menu = new MenuWindow(this);

                RaidUtilities.OnRaidEnd += HandleRaidEnd;
                RaidUtilities.OnRaidDead += HandleRaidDead;
                SceneManager.sceneLoaded += HandleSceneLoaded;

                _ready = true;
                Log.Info("v" + ModVersion + " 已加载，配置文件: " + Config.ConfigPath);

                if (Config.FirstRun)
                {
                    Menu.Open();
                    ApplyAll(true);
                }
            }
            catch (Exception e)
            {
                Log.Error("初始化失败: " + e);
            }
        }

        protected override void OnBeforeDeactivate()
        {
            try
            {
                RaidUtilities.OnRaidEnd -= HandleRaidEnd;
                RaidUtilities.OnRaidDead -= HandleRaidDead;
                SceneManager.sceneLoaded -= HandleSceneLoaded;
                if (Rules != null) Rules.RestoreOriginals();
            }
            catch (Exception e) { Log.Error("卸载异常: " + e); }
        }

        private void Update()
        {
            if (!_ready) return;

            try
            {
                if (!_diagDone)
                {
                    _diagTimer += Time.unscaledDeltaTime;
                    if (_diagTimer > 2f)
                    {
                        _diagDone = true;
                        try
                        {
                            UnityEngine.InputSystem.Keyboard kb = UnityEngine.InputSystem.Keyboard.current;
                            Log.Info("diag: Update 运行中, Keyboard.current=" + (kb != null) +
                                     (kb != null ? (", F8.isPressed=" + kb[UnityEngine.InputSystem.Key.F8].isPressed) : ""));
                        }
                        catch (Exception e) { Log.Info("diag 失败: " + e.Message); }
                    }
                }

                if (Menu != null && InputCompat.Pressed(Config.ToggleKey))
                    Menu.Toggle();

                if (Menu != null && Menu.Dirty)
                {
                    Menu.Dirty = false;
                    ApplyAll(false);
                }

                // 游戏管理器可能晚于 Mod 出现，这里做低频补挂
                _retryTimer += Time.unscaledDeltaTime;
                if (_retryTimer > 2f)
                {
                    _retryTimer = 0f;
                    if (Config.Enabled && !_appliedOnce)
                        ApplyAll(false);
                }
            }
            catch (Exception e) { Log.Error("Update 异常: " + e); }
        }

        private void OnGUI()
        {
            if (!_ready || Menu == null) return;
            try { Menu.Draw(); }
            catch (Exception e) { Log.Error("OnGUI 异常: " + e); }
        }

        private void OnDestroy()
        {
            try
            {
                RaidUtilities.OnRaidEnd -= HandleRaidEnd;
                RaidUtilities.OnRaidDead -= HandleRaidDead;
                SceneManager.sceneLoaded -= HandleSceneLoaded;
            }
            catch { }
        }

        // ───────────────────────────── 事件 ─────────────────────────────

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            try
            {
                _appliedOnce = false;
                StartCoroutine(ApplyAfterScene(scene.name));
            }
            catch (Exception e) { Log.Error("场景加载处理失败: " + e); }
        }

        private IEnumerator ApplyAfterScene(string sceneName)
        {
            // 等 LevelConfig / GameRulesManager 实例化
            yield return null;
            yield return null;

            if (!Config.Enabled) yield break;

            ApplyAll(false);
            Log.Info("场景 " + sceneName + " 已应用难度预设");
        }

        private void HandleRaidEnd(RaidUtilities.RaidInfo raidInfo)
        {
            try
            {
                bool dead = false;
                try { dead = raidInfo.dead; } catch { }

                if (Score != null && Config.HiddenScoreEnabled)
                {
                    Score.OnRaidEnd(dead);
                    Config.Save();
                }

                ApplyAll(false);
            }
            catch (Exception e) { Log.Error("RaidEnd 处理失败: " + e); }
        }

        private void HandleRaidDead(RaidUtilities.RaidInfo raidInfo)
        {
            // 死亡结算可能先于 OnRaidEnd，这里不重复扣分
        }

        // ───────────────────────────── 应用 ─────────────────────────────

        /// <summary>把当前配置应用到游戏规则与关卡爆率。</summary>
        internal void ApplyAll(bool saveConfig)
        {
            if (Rules != null) Rules.Apply();
            if (Loot != null) Loot.Apply();
            _appliedOnce = true;
            if (saveConfig && Config != null) Config.Save();
        }
    }
}
