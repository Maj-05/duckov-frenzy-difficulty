using System;
using UnityEngine;

namespace DeltaForceDifficulty
{
    /// <summary>
    /// 游戏内菜单：F8 呼出。
    /// 使用绝对坐标绘制（不走 GUILayout），避免游戏自定义 GUISkin 行高过小导致的控件重叠；
    /// 绘制前把 GUI.matrix 重置为单位矩阵，保证在高分屏 / UI 缩放下尺寸正确。
    /// </summary>
    internal class MenuWindow
    {
        private const float W = 560f;
        private const float H = 620f;
        private const float Pad = 16f;

        private readonly ModBehaviour _mod;

        private bool _visible;
        private Rect _rect = new Rect(60f, 60f, W, H);
        private Vector2 _scroll;
        private bool _prevCursorVisible;
        private CursorLockMode _prevLockMode;
        private bool _styleReady;

        private GUISkin _skin;
        private GUIStyle _title;
        private GUIStyle _section;
        private GUIStyle _hint;
        private GUIStyle _btn;
        private GUIStyle _btnSel;
        private Texture2D _bg;
        private Texture2D _btnTex;
        private Texture2D _btnHover;
        private Texture2D _btnActive;
        private Texture2D _selTex;
        private Texture2D _lineTex;

        public bool Dirty;

        private ModConfig C { get { return _mod.Config; } }
        private bool En { get { return Loc.En; } }

        public MenuWindow(ModBehaviour mod)
        {
            _mod = mod;
            Recenter();
        }

        private void Recenter()
        {
            _rect.width = Mathf.Min(W, Screen.width - 40f);
            _rect.height = Mathf.Min(H, Screen.height - 60f);
            _rect.x = Mathf.Max(20f, (Screen.width - _rect.width) * 0.5f);
            _rect.y = Mathf.Max(20f, (Screen.height - _rect.height) * 0.5f);
        }

        public bool Visible { get { return _visible; } }

        public void Toggle()
        {
            if (_visible) Close(); else Open();
        }

        public void Open()
        {
            if (_visible) return;
            _visible = true;
            _scroll = Vector2.zero;
            Recenter();
            _prevCursorVisible = Cursor.visible;
            _prevLockMode = Cursor.lockState;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }

        public void Close()
        {
            if (!_visible) return;
            _visible = false;
            Cursor.visible = _prevCursorVisible;
            Cursor.lockState = _prevLockMode;
        }

        public void Draw()
        {
            if (!_visible) { DrawCornerButton(); return; }
            EnsureStyles();

            Matrix4x4 oldMatrix = GUI.matrix;
            GUISkin oldSkin = GUI.skin;
            Color oldColor = GUI.color;

            GUI.matrix = Matrix4x4.identity;
            GUI.skin = _skin;

            try
            {
                _rect = GUI.Window(0x0DFD, _rect, DrawWindow, GUIContent.none, GUIStyle.none);
            }
            finally
            {
                GUI.skin = oldSkin;
                GUI.matrix = oldMatrix;
                GUI.color = oldColor;
            }
        }

        private void DrawCornerButton()
        {
            if (_mod.Config == null || !_mod.Config.ShowMenuButton) return;
            EnsureStyles();

            Matrix4x4 oldMatrix = GUI.matrix;
            GUISkin oldSkin = GUI.skin;
            GUI.matrix = Matrix4x4.identity;
            GUI.skin = _skin;
            try
            {
                Rect r = new Rect(Screen.width - 128f, 10f, 118f, 28f);
                if (GUI.Button(r, Loc.T("菜单 (F8)", "Menu (F8)"), _btn))
                    Open();
            }
            finally
            {
                GUI.skin = oldSkin;
                GUI.matrix = oldMatrix;
            }
        }

        // ───────────────────────────── 样式 ─────────────────────────────

        private void EnsureStyles()
        {
            if (_styleReady) return;

            _bg = Tex(new Color(0.06f, 0.07f, 0.09f, 0.97f));
            _btnTex = Tex(new Color(0.20f, 0.23f, 0.27f, 1f));
            _btnHover = Tex(new Color(0.30f, 0.34f, 0.40f, 1f));
            _btnActive = Tex(new Color(0.16f, 0.45f, 0.28f, 1f));
            _selTex = Tex(new Color(0.29f, 0.55f, 0.36f, 1f));
            _lineTex = Tex(new Color(0.24f, 0.27f, 0.31f, 1f));

            _skin = ScriptableObject.CreateInstance<GUISkin>();
            _skin.font = GUI.skin.font;

            _skin.box = new GUIStyle(GUI.skin.box);
            _skin.horizontalSlider = new GUIStyle(GUI.skin.horizontalSlider);
            _skin.horizontalSliderThumb = new GUIStyle(GUI.skin.horizontalSliderThumb);

            _skin.label = new GUIStyle(GUI.skin.label);
            _skin.label.fontSize = 14;
            _skin.label.normal.textColor = Color.white;
            _skin.label.wordWrap = false;

            _title = new GUIStyle(_skin.label);
            _title.fontSize = 20;
            _title.fontStyle = FontStyle.Bold;

            _section = new GUIStyle(_skin.label);
            _section.fontSize = 15;
            _section.fontStyle = FontStyle.Bold;
            _section.normal.textColor = new Color(0.95f, 0.78f, 0.35f);

            _hint = new GUIStyle(_skin.label);
            _hint.fontSize = 12;
            _hint.normal.textColor = new Color(0.72f, 0.74f, 0.78f);

            _btn = new GUIStyle(GUI.skin.button);
            _btn.fontSize = 13;
            _btn.normal.background = _btnTex;
            _btn.hover.background = _btnHover;
            _btn.active.background = _btnActive;
            _btn.normal.textColor = Color.white;
            _btn.hover.textColor = Color.white;
            _btn.active.textColor = Color.white;
            _btn.border = new RectOffset(2, 2, 2, 2);

            _btnSel = new GUIStyle(_btn);
            _btnSel.normal.background = _selTex;
            _btnSel.hover.background = _selTex;

            _skin.button = _btn;
            _skin.toggle = new GUIStyle(GUI.skin.toggle);
            _skin.toggle.fontSize = 13;
            _skin.toggle.normal.textColor = Color.white;
            _skin.toggle.hover.textColor = Color.white;
            _skin.toggle.active.textColor = Color.white;

            _styleReady = true;
        }

        private static Texture2D Tex(Color c)
        {
            Texture2D t = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            t.SetPixel(0, 0, c);
            t.Apply();
            t.hideFlags = HideFlags.HideAndDontSave;
            return t;
        }

        // ───────────────────────────── 绘制 ─────────────────────────────

        private void DrawWindow(int id)
        {
            float w = _rect.width;
            float h = _rect.height;

            GUI.DrawTexture(new Rect(0f, 0f, w, h), _bg);

            // 标题栏
            GUI.Label(new Rect(Pad, 8f, w - 120f, 30f), Loc.T("三角洲难度  Delta Force Difficulty", "Delta Force Difficulty"), _title);
            if (GUI.Button(new Rect(w - 78f, 10f, 60f, 26f), En ? "中文" : "EN", _btn))
            {
                Loc.En = !Loc.En;
                C.Language = Loc.En ? "en" : "zh";
                C.Save();
            }
            GUI.DrawTexture(new Rect(Pad, 42f, w - Pad * 2f, 1f), _lineTex);
            GUI.Label(new Rect(Pad, 46f, w - Pad * 2f, 20f),
                Loc.T("逃离鸭科夫 · 机密 / 绝密 难度模组  v2.0", "Escape from Duckov · Confidential / Top Secret  v2.0"), _hint);

            float contentH = 760f;
            Rect view = new Rect(0f, 70f, w, h - 70f);
            Rect inner = new Rect(0f, 0f, w - 20f, contentH);
            _scroll = GUI.BeginScrollView(view, _scroll, inner);
            float y = 4f;

            // 启用
            C.Enabled = GUI.Toggle(new Rect(Pad, y, w - Pad * 2f, 24f), C.Enabled,
                Loc.T("  启用模组（关闭后恢复原版数值）", "  Enable mod (restores vanilla when off)"));
            y += 32f;

            // 预设
            GUI.Label(new Rect(Pad, y, 300f, 22f), Loc.T("难度预设", "Difficulty preset"), _section);
            y += 28f;

            float bw = (w - Pad * 2f - 24f) / 4f;
            for (int i = 0; i < 4; i++)
            {
                Rect br = new Rect(Pad + i * (bw + 8f), y, bw, 32f);
                if (GUI.Button(br, DifficultyPreset.NameOf(i, En), (C.Preset == i) ? _btnSel : _btn))
                {
                    C.ApplyPreset(i);
                    Dirty = true;
                }
            }
            y += 40f;
            GUI.Label(new Rect(Pad, y, w - Pad * 2f, 18f),
                Loc.T("当前：", "Current: ") + DifficultyPreset.NameOf(C.Preset, En) +
                (C.Preset == 4 ? "" : Loc.T("   （拖动滑条自动切换为自定义）", "   (moving a slider switches to Custom)")), _hint);
            y += 28f;

            // 战斗参数
            GUI.Label(new Rect(Pad, y, 400f, 22f), Loc.T("战斗参数（相对原版倍率）", "Combat multipliers (vs. vanilla)"), _section);
            y += 26f;
            C.DamageToPlayer = Slider(y, Loc.T("对玩家伤害", "Damage to player"), C.DamageToPlayer, 0.2f, 5f); y += 28f;
            C.EnemyHealth = Slider(y, Loc.T("敌人生命", "Enemy health"), C.EnemyHealth, 0.2f, 8f); y += 28f;
            C.ReactionTime = Slider(y, Loc.T("敌人反应时间（越小越快）", "Enemy reaction time (lower = faster)"), C.ReactionTime, 0.2f, 2f); y += 28f;
            C.AttackInterval = Slider(y, Loc.T("敌人攻击间隔", "Enemy attack interval"), C.AttackInterval, 0.2f, 2f); y += 28f;
            C.AttackDuration = Slider(y, Loc.T("敌人攻击前摇", "Enemy attack wind-up"), C.AttackDuration, 0.2f, 2f); y += 28f;
            C.Recoil = Slider(y, Loc.T("玩家后坐力", "Player recoil"), C.Recoil, 0.2f, 3f); y += 32f;

            bool fog = GUI.Toggle(new Rect(Pad, y, 260f, 24f), C.FogOfWar, Loc.T("  战争迷雾", "  Fog of war"));
            if (fog != C.FogOfWar) { C.FogOfWar = fog; C.Preset = 4; Dirty = true; }
            y += 26f;
            bool debuff = GUI.Toggle(new Rect(Pad, y, 300f, 24f), C.AdvancedDebuff, Loc.T("  高级负面状态模式", "  Advanced debuff mode"));
            if (debuff != C.AdvancedDebuff) { C.AdvancedDebuff = debuff; C.Preset = 4; Dirty = true; }
            y += 34f;

            // 物资
            GUI.Label(new Rect(Pad, y, 300f, 22f), Loc.T("物资爆率", "Loot"), _section);
            y += 26f;
            C.LootItemCount = Slider(y, Loc.T("物资数量倍率", "Item count"), C.LootItemCount, 0.2f, 6f); y += 28f;
            C.LootQuality = Slider(y, Loc.T("高品质概率倍率", "High-quality chance"), C.LootQuality, 0.2f, 6f); y += 34f;

            // 隐藏分
            GUI.Label(new Rect(Pad, y, 300f, 22f), Loc.T("隐藏分", "Hidden score"), _section);
            y += 26f;
            bool hs = GUI.Toggle(new Rect(Pad, y, w - Pad * 2f, 24f), C.HiddenScoreEnabled,
                Loc.T("  启用隐藏分（分数越高越难、物资越好）", "  Enable (higher = harder, better loot)"));
            if (hs != C.HiddenScoreEnabled) { C.HiddenScoreEnabled = hs; Dirty = true; }
            y += 26f;

            string factorText = string.Format(
                Loc.T("当前分数：{0}    难度系数 x{1:0.00}    爆率系数 x{2:0.00}", "Score: {0}    difficulty x{1:0.00}    loot x{2:0.00}"),
                C.HiddenScore,
                _mod.Score != null ? _mod.Score.DifficultyFactor : 1f,
                _mod.Score != null ? _mod.Score.LootFactor : 1f);
            GUI.Label(new Rect(Pad, y, w - Pad * 2f, 18f), factorText, _hint);
            y += 24f;

            if (GUI.Button(new Rect(Pad, y, 70f, 26f), "+50", _btn))
            { C.HiddenScore = Mathf.Clamp(C.HiddenScore + 50, 0, 1000); Dirty = true; }
            if (GUI.Button(new Rect(Pad + 78f, y, 70f, 26f), "-50", _btn))
            { C.HiddenScore = Mathf.Clamp(C.HiddenScore - 50, 0, 1000); Dirty = true; }
            if (GUI.Button(new Rect(Pad + 156f, y, 110f, 26f), Loc.T("重置为 500", "Reset to 500"), _btn))
            { C.HiddenScore = 500; Dirty = true; }
            y += 36f;

            // 状态
            GUI.Label(new Rect(Pad, y, 200f, 22f), Loc.T("状态", "Status"), _section);
            y += 24f;
            GUI.Label(new Rect(Pad, y, w - Pad * 2f, 18f), "· " + (_mod.Rules != null ? _mod.Rules.Status : "-"), _hint); y += 18f;
            GUI.Label(new Rect(Pad, y, w - Pad * 2f, 18f), "· " + (_mod.Loot != null ? _mod.Loot.Status : "-"), _hint); y += 18f;
            GUI.Label(new Rect(Pad, y, w - Pad * 2f, 18f), "· " + (C.Enabled ? Loc.T("已应用", "applied") : Loc.T("未启用", "disabled")), _hint); y += 28f;

            // 操作
            float bw2 = (w - Pad * 2f - 16f) / 3f;
            if (GUI.Button(new Rect(Pad, y, bw2, 34f), Loc.T("应用并保存", "Apply & save"), _btn))
                _mod.ApplyAll(true);
            if (GUI.Button(new Rect(Pad + bw2 + 8f, y, bw2, 34f), Loc.T("恢复原版", "Restore vanilla"), _btn))
            { C.ApplyPreset(0); _mod.ApplyAll(true); }
            if (GUI.Button(new Rect(Pad + (bw2 + 8f) * 2f, y, bw2, 34f), Loc.T("关闭", "Close"), _btn))
                Close();
            y += 42f;

            GUI.Label(new Rect(Pad, y, w - Pad * 2f, 18f),
                string.Format(Loc.T("快捷键：{0} 打开/关闭菜单", "Hotkey: {0} to toggle this menu"), C.ToggleKey), _hint);

            GUI.EndScrollView();

            GUI.DragWindow(new Rect(0f, 0f, w - 90f, 40f));
        }

        private float Slider(float y, string label, float value, float min, float max)
        {
            float w = _rect.width;
            GUI.Label(new Rect(Pad, y + 2f, 236f, 20f), label);
            float nv = GUI.HorizontalSlider(new Rect(Pad + 240f, y + 8f, w - Pad * 2f - 300f, 16f), value, min, max);
            nv = Mathf.Round(nv * 100f) / 100f;
            GUI.Label(new Rect(w - Pad - 54f, y + 2f, 54f, 20f), nv.ToString("0.00"));

            if (Mathf.Abs(nv - value) > 0.0001f)
            {
                C.Preset = 4;
                Dirty = true;
            }
            return nv;
        }
    }
}
