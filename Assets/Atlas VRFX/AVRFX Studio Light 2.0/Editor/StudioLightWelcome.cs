#if UNITY_EDITOR
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace AtlasVRFX.StudioLight
{
    /// <summary>
    /// One-time thank-you window the first time this project sees
    /// AVRFX Studio Light 2.0 (including after package import).
    /// </summary>
    [InitializeOnLoad]
    internal static class StudioLightWelcomeBootstrap
    {
        const string PrefPrefix = "AtlasVRFX.StudioLight2.WelcomeShown.v1.";
        const string AssetRoot = "Assets/Atlas VRFX/AVRFX Studio Light 2.0";

        static StudioLightWelcomeBootstrap()
        {
            AssetDatabase.importPackageCompleted += _ => EditorApplication.delayCall += TryShow;
            EditorApplication.delayCall += TryShow;
        }

        static string PrefKey => PrefPrefix + Application.dataPath.GetHashCode();

        static void TryShow()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (EditorPrefs.GetBool(PrefKey, false)) return;
            if (!AssetDatabase.IsValidFolder(AssetRoot)) return;

            EditorPrefs.SetBool(PrefKey, true);
            StudioLightWelcomeWindow.Open();
        }
    }

    internal sealed class StudioLightWelcomeWindow : EditorWindow
    {
        const string DiscordUrl = "https://atlasvrfx.gumroad.com/discord";
        const string ReviewUrl = "https://atlasvrfx.gumroad.com/l/PlaceableStudioLight";
        const string DocsUrl = "https://atlasvrfx.gumroad.com/docs";
        const string TermsUrl = "https://atlasvrfx.gumroad.com/terms";
        const string StoreUrl = "https://atlasvrfx.gumroad.com";
        const float WindowWidth = 680f;
        const float PadX = 32f;
        const float PadY = 24f;

        // Brand tokens (BRAND-SPEC / store dark)
        static readonly Color Ink = new Color(0.031f, 0.035f, 0.043f);          // #08090B
        static readonly Color InkRaise = new Color(0.063f, 0.075f, 0.086f);     // #101318
        static readonly Color Rule = new Color(0.518f, 0.651f, 0.816f);         // #84A6D0
        static readonly Color GlowHead = new Color(0.290f, 0.392f, 0.533f);     // #4A6488
        static readonly Color Halo = new Color(0.800f, 0.890f, 1f);             // #CCE3FF
        static readonly Color Muted = new Color(0.549f, 0.635f, 0.745f);        // #8CA2BE
        static readonly Color Muted2 = new Color(0.565f, 0.635f, 0.729f);       // #90A2BA
        static readonly Color Cool = new Color(0.929f, 0.965f, 1f);             // #EDF6FF
        static readonly Color TextHi = new Color(0.906f, 0.933f, 0.969f);       // #E7EEF7
        static readonly Color PanelLine = new Color(0.518f, 0.651f, 0.816f, 0.22f);
        static readonly Color BtnSecondary = new Color(0.090f, 0.106f, 0.133f);
        static readonly Color BtnSecondaryHover = new Color(0.145f, 0.175f, 0.230f);

        string _versionLine = "AVRFX Studio Light 2.0.0";
        string _versionNumber = "2.0.0";
        string _releaseDate = "";
        bool _stylesReady;
        bool _logoOwned;
        bool _clearedFocus;
        GUIStyle _kickerStyle;
        GUIStyle _titleStyle;
        GUIStyle _bodyStyle;
        GUIStyle _metaStyle;
        GUIStyle _btnLabelStyle;
        GUIStyle _ghostLabelStyle;
        Texture2D _raiseTex;
        Texture2D _ruleTex;
        Texture2D _pageGradTex;
        Texture2D _haloTex;
        Texture2D _beamTex;
        Texture2D _vignetteTex;
        Texture2D _primaryTex;
        Texture2D _primaryHoverTex;
        Texture2D _secondaryTex;
        Texture2D _secondaryHoverTex;
        Texture2D _logo;

        public static void Open()
        {
            var window = GetWindow<StudioLightWelcomeWindow>(true, "AVRFX Studio Light", true);
            window.minSize = new Vector2(WindowWidth, 480f);
            window.maxSize = new Vector2(WindowWidth, 900f);
            var p = window.position;
            window.position = new Rect(p.x, p.y, WindowWidth, 560f);
            window.ShowUtility();
            window.Focus();
        }

        void OnEnable()
        {
            LoadVersionInfo();
            LoadLogo();
            _clearedFocus = false;
            titleContent = new GUIContent("AVRFX Studio Light");
        }

        void OnDisable()
        {
            DestroyTex(ref _raiseTex);
            DestroyTex(ref _ruleTex);
            DestroyTex(ref _pageGradTex);
            DestroyTex(ref _haloTex);
            DestroyTex(ref _beamTex);
            DestroyTex(ref _vignetteTex);
            DestroyTex(ref _primaryTex);
            DestroyTex(ref _primaryHoverTex);
            DestroyTex(ref _secondaryTex);
            DestroyTex(ref _secondaryHoverTex);
            if (_logoOwned) DestroyTex(ref _logo);
            else _logo = null;
            _logoOwned = false;
            _stylesReady = false;
        }

        static void DestroyTex(ref Texture2D tex)
        {
            if (tex == null) return;
            DestroyImmediate(tex);
            tex = null;
        }

        void LoadLogo()
        {
            if (_logo != null) return;

            try
            {
                var abs = Path.Combine(
                    Application.dataPath,
                    "Atlas VRFX",
                    "AVRFX Studio Light 2.0",
                    "Editor",
                    "AtlasVRFXLogo.png");
                if (File.Exists(abs))
                {
                    var data = File.ReadAllBytes(abs);
                    var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false)
                    {
                        hideFlags = HideFlags.HideAndDontSave,
                        filterMode = FilterMode.Bilinear,
                        wrapMode = TextureWrapMode.Clamp
                    };
                    if (tex.LoadImage(data, false))
                    {
                        _logo = tex;
                        _logoOwned = true;
                        return;
                    }
                    DestroyImmediate(tex);
                }
            }
            catch
            {
                // Fall through.
            }

            _logo = AssetDatabase.LoadAssetAtPath<Texture2D>(
                "Assets/Atlas VRFX/AVRFX Studio Light 2.0/Editor/AtlasVRFXLogo.png");
            _logoOwned = false;
        }

        void LoadVersionInfo()
        {
            _versionLine = "AVRFX Studio Light 2.0.0";
            _versionNumber = "2.0.0";
            _releaseDate = "";

            try
            {
                var abs = Path.Combine(
                    Application.dataPath,
                    "Atlas VRFX",
                    "AVRFX Studio Light 2.0",
                    "VERSION.txt");
                if (!File.Exists(abs)) return;
                var first = (File.ReadAllLines(abs)[0] ?? "").Trim();
                if (string.IsNullOrEmpty(first)) return;

                _versionLine = first;

                var ver = Regex.Match(first, @"\d+\.\d+\.\d+");
                if (ver.Success) _versionNumber = ver.Value;

                var date = Regex.Match(first, @"\((\d{4}-\d{2}-\d{2})\)");
                if (date.Success)
                {
                    if (System.DateTime.TryParse(date.Groups[1].Value, out var dt))
                        _releaseDate = dt.ToString("d MMMM yyyy");
                    else
                        _releaseDate = date.Groups[1].Value;
                }
            }
            catch
            {
                // Keep fallbacks above.
            }
        }

        static GUIStyle MakeLabelStyle(int size, FontStyle style, Color color, bool wrap)
        {
            return new GUIStyle(EditorStyles.label)
            {
                fontSize = size,
                fontStyle = style,
                wordWrap = wrap,
                richText = true,
                alignment = TextAnchor.UpperLeft,
                margin = new RectOffset(0, 0, 0, 0),
                padding = new RectOffset(0, 0, 0, 0),
                normal = { textColor = color, background = null },
                hover = { textColor = color, background = null },
                active = { textColor = color, background = null },
                focused = { textColor = color, background = null },
                onNormal = { textColor = color, background = null },
                onHover = { textColor = color, background = null },
                onActive = { textColor = color, background = null },
                onFocused = { textColor = color, background = null }
            };
        }

        void EnsureStyles()
        {
            if (_stylesReady) return;

            _raiseTex = MakeSolid(InkRaise);
            _ruleTex = MakeSolid(Rule);
            _pageGradTex = MakePageGradient(256);
            _haloTex = MakeRadial(Halo, 160);
            _beamTex = MakeBeam(Cool, 128, 256);
            _vignetteTex = MakeVignette(160);
            _primaryTex = MakeSolid(Rule);
            _primaryHoverTex = MakeSolid(Cool);
            _secondaryTex = MakeSolid(BtnSecondary);
            _secondaryHoverTex = MakeSolid(BtnSecondaryHover);

            _kickerStyle = MakeLabelStyle(11, FontStyle.Bold, Rule, false);
            _titleStyle = MakeLabelStyle(18, FontStyle.Bold, TextHi, false);
            _bodyStyle = MakeLabelStyle(12, FontStyle.Normal, Muted2, true);
            _metaStyle = MakeLabelStyle(11, FontStyle.Normal, Muted, false);

            _btnLabelStyle = MakeLabelStyle(12, FontStyle.Bold, Ink, false);
            _btnLabelStyle.alignment = TextAnchor.MiddleCenter;
            _ghostLabelStyle = MakeLabelStyle(11, FontStyle.Normal, Muted, false);
            _ghostLabelStyle.alignment = TextAnchor.MiddleCenter;

            _stylesReady = true;
        }

        static Texture2D MakeSolid(Color color)
        {
            // 8x8 solid — IMGUI hover is unreliable on 1x1 backgrounds.
            var t = new Texture2D(8, 8) { hideFlags = HideFlags.HideAndDontSave, filterMode = FilterMode.Point };
            var pixels = new Color[64];
            for (var i = 0; i < pixels.Length; i++) pixels[i] = color;
            t.SetPixels(pixels);
            t.Apply();
            return t;
        }

        static Texture2D MakePageGradient(int height)
        {
            // Full-bleed raise → ink → black with smooth falloff (no mid-band hard cut).
            var top = InkRaise;
            var mid = Ink;
            var bottom = Color.black;
            var t = new Texture2D(1, height)
            {
                hideFlags = HideFlags.HideAndDontSave,
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            for (var y = 0; y < height; y++)
            {
                var a = y / (float)(height - 1);
                // Smoothstep keeps the transition soft across the whole window.
                var s = a * a * (3f - 2f * a);
                Color c;
                if (s < 0.55f)
                {
                    var u = s / 0.55f;
                    u = u * u * (3f - 2f * u);
                    c = Color.Lerp(top, mid, u);
                }
                else
                {
                    var u = (s - 0.55f) / 0.45f;
                    u = u * u * (3f - 2f * u);
                    c = Color.Lerp(mid, bottom, u);
                }
                t.SetPixel(0, height - 1 - y, c);
            }
            t.Apply();
            return t;
        }

        static Texture2D MakeRadial(Color color, int size)
        {
            var t = new Texture2D(size, size)
            {
                hideFlags = HideFlags.HideAndDontSave,
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            var cx = (size - 1) * 0.5f;
            for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
            {
                var nx = (x - cx) / cx;
                var ny = (y - cx) / cx;
                var d = Mathf.Sqrt(nx * nx + ny * ny);
                var a = Mathf.Clamp01(1f - d);
                a *= a * a; // soft edge, no hard circle rim
                t.SetPixel(x, y, new Color(color.r, color.g, color.b, a * 0.2f));
            }
            t.Apply();
            return t;
        }

        static Texture2D MakeBeam(Color color, int width, int height)
        {
            var t = new Texture2D(width, height)
            {
                hideFlags = HideFlags.HideAndDontSave,
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++)
            {
                var nx = (x / (float)(width - 1) - 0.5f) * 2f;
                var ny = y / (float)(height - 1);
                var edge = Mathf.Exp(-nx * nx * 2.4f);
                // Fade all the way to transparent at the bottom — no hard cut.
                var fall = Mathf.Pow(1f - ny, 2.2f);
                var a = edge * fall * 0.12f;
                t.SetPixel(x, y, new Color(color.r, color.g, color.b, a));
            }
            t.Apply();
            return t;
        }

        static Texture2D MakeVignette(int size)
        {
            var t = new Texture2D(size, size)
            {
                hideFlags = HideFlags.HideAndDontSave,
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            var cx = (size - 1) * 0.5f;
            for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
            {
                var nx = (x - cx) / (cx * 1.2f);
                var ny = (y - cx) / (cx * 1.05f);
                var d = Mathf.Sqrt(nx * nx + ny * ny);
                var a = Mathf.Clamp01((d - 0.35f) / 0.9f);
                a *= a;
                t.SetPixel(x, y, new Color(0f, 0f, 0f, a * 0.5f));
            }
            t.Apply();
            return t;
        }

        void DrawBackground()
        {
            var full = new Rect(0, 0, position.width, position.height);
            GUI.DrawTexture(full, _pageGradTex, ScaleMode.StretchToFill);

            // Soft atmosphere across the full window (fades out, no mid-cut).
            GUI.DrawTexture(
                new Rect(-position.width * 0.1f, -position.height * 0.08f, position.width * 1.2f, position.height * 0.7f),
                _haloTex,
                ScaleMode.ScaleToFit);
            GUI.DrawTexture(
                new Rect((position.width - position.width * 0.55f) * 0.5f, -20f, position.width * 0.55f, position.height * 0.85f),
                _beamTex,
                ScaleMode.StretchToFill);

            var prev = GUI.color;
            GUI.color = new Color(GlowHead.r, GlowHead.g, GlowHead.b, 0.25f);
            GUI.DrawTexture(
                new Rect(position.width * 0.05f, position.height * 0.45f, position.width * 0.9f, position.height * 0.7f),
                _haloTex,
                ScaleMode.ScaleToFit);
            GUI.color = prev;

            GUI.DrawTexture(full, _vignetteTex, ScaleMode.StretchToFill);
            GUI.DrawTexture(new Rect(0, 0, 3f, position.height), _ruleTex, ScaleMode.StretchToFill);
        }

        bool DrawFilledButton(string label, bool primary)
        {
            var rect = GUILayoutUtility.GetRect(1f, 36f, GUILayout.ExpandWidth(true));
            rect.height = 36f;
            GUILayout.Space(8f);

            var e = Event.current;
            var hover = rect.Contains(e.mousePosition);
            var pressed = hover && e.type == EventType.MouseDown && e.button == 0;
            var clicked = hover && e.type == EventType.MouseUp && e.button == 0;

            Texture2D bg;
            Color labelColor;
            if (primary)
            {
                bg = hover ? _primaryHoverTex : _primaryTex;
                labelColor = Ink;
            }
            else
            {
                bg = hover ? _secondaryHoverTex : _secondaryTex;
                labelColor = hover ? Color.white : TextHi;
            }

            if (e.type == EventType.Repaint)
            {
                GUI.DrawTexture(rect, bg, ScaleMode.StretchToFill);
                if (primary)
                    EditorGUI.DrawRect(new Rect(rect.x, rect.y, rect.width, 1f), new Color(1f, 1f, 1f, hover ? 0.55f : 0.28f));
                else if (hover)
                    EditorGUI.DrawRect(new Rect(rect.x, rect.y, rect.width, 1f), new Color(Rule.r, Rule.g, Rule.b, 0.55f));
                else
                    EditorGUI.DrawRect(new Rect(rect.x, rect.y, rect.width, 1f), new Color(Rule.r, Rule.g, Rule.b, 0.18f));

                var prev = _btnLabelStyle.normal.textColor;
                _btnLabelStyle.normal.textColor = labelColor;
                _btnLabelStyle.hover.textColor = labelColor;
                GUI.Label(rect, label, _btnLabelStyle);
                _btnLabelStyle.normal.textColor = prev;
                _btnLabelStyle.hover.textColor = prev;
            }

            if (hover) Repaint();
            if (clicked)
            {
                e.Use();
                return true;
            }
            if (pressed) e.Use();
            return false;
        }

        bool DrawGhostButton(string label, float width = 0f)
        {
            var opt = width > 0f
                ? new[] { GUILayout.Width(width), GUILayout.Height(26f) }
                : new[] { GUILayout.Height(26f) };
            var rect = GUILayoutUtility.GetRect(new GUIContent(label), _ghostLabelStyle, opt);
            rect.height = 26f;

            var e = Event.current;
            var hover = rect.Contains(e.mousePosition);
            var clicked = hover && e.type == EventType.MouseUp && e.button == 0;

            if (e.type == EventType.Repaint)
            {
                if (hover)
                    GUI.DrawTexture(rect, _secondaryHoverTex, ScaleMode.StretchToFill);
                var prev = _ghostLabelStyle.normal.textColor;
                _ghostLabelStyle.normal.textColor = hover ? Cool : Muted;
                _ghostLabelStyle.hover.textColor = _ghostLabelStyle.normal.textColor;
                GUI.Label(rect, label, _ghostLabelStyle);
                _ghostLabelStyle.normal.textColor = prev;
                _ghostLabelStyle.hover.textColor = prev;
            }

            if (hover) Repaint();
            if (clicked)
            {
                e.Use();
                return true;
            }
            return false;
        }

        void OnGUI()
        {
            EnsureStyles();
            if (_logo == null) LoadLogo();
            if (!_clearedFocus)
            {
                GUI.FocusControl(null);
                _clearedFocus = true;
            }

            DrawBackground();

            GUILayout.BeginArea(new Rect(PadX + 3f, PadY, position.width - PadX * 2f - 3f, position.height));

            if (_logo != null)
            {
                var logoSize = 56f;
                var logoRect = GUILayoutUtility.GetRect(logoSize, logoSize, GUILayout.Width(logoSize), GUILayout.Height(logoSize));
                GUI.DrawTexture(logoRect, _logo, ScaleMode.ScaleToFit, true);
                GUILayout.Space(12f);
            }

            GUILayout.Label("ATLAS VRFX", _kickerStyle);
            GUILayout.Space(6f);
            GUILayout.Label("Thank you for purchasing Atlas VRFX Studio Light", _titleStyle);

            GUILayout.Space(14f);
            var ruleRect = GUILayoutUtility.GetRect(66f, 2f, GUILayout.Width(66f), GUILayout.Height(2f));
            GUI.DrawTexture(ruleRect, _ruleTex, ScaleMode.StretchToFill);

            GUILayout.Space(16f);

            var metaRect = GUILayoutUtility.GetRect(1f, 60f, GUILayout.ExpandWidth(true));
            DrawPanel(metaRect);
            GUI.DrawTexture(new Rect(metaRect.x, metaRect.y, 3f, metaRect.height), _ruleTex, ScaleMode.StretchToFill);
            var metaInner = new Rect(metaRect.x + 16f, metaRect.y + 12f, metaRect.width - 28f, metaRect.height - 20f);
            GUI.Label(new Rect(metaInner.x, metaInner.y, metaInner.width, 18f),
                "Version  " + _versionNumber, _metaStyle);
            GUI.Label(new Rect(metaInner.x, metaInner.y + 20f, metaInner.width, 18f),
                string.IsNullOrEmpty(_releaseDate) ? _versionLine : "Released  " + _releaseDate,
                _metaStyle);

            GUILayout.Space(16f);
            GUILayout.Label(
                "Drag <b>one</b> prefab onto your avatar root. Open the docs for the full setup guide.",
                _bodyStyle);
            GUILayout.Space(8f);
            GUILayout.Label(
                "Upgrading from 1.x? Remove 1.x first. Support is on Discord. If you find the light useful, a Gumroad review helps a great deal.",
                _bodyStyle);

            GUILayout.Space(24f);

            if (DrawFilledButton("Open Documentation", true))
                Application.OpenURL(DocsUrl);
            if (DrawFilledButton("Join the AVRFX Discord", false))
                Application.OpenURL(DiscordUrl);
            if (DrawFilledButton("Leave a Review on Gumroad", false))
                Application.OpenURL(ReviewUrl);

            GUILayout.Space(8f);
            using (new GUILayout.HorizontalScope())
            {
                if (DrawGhostButton("Terms of Service"))
                    Application.OpenURL(TermsUrl);
                GUILayout.Space(8f);
                if (DrawGhostButton("Store"))
                    Application.OpenURL(StoreUrl);
                GUILayout.FlexibleSpace();
                if (DrawGhostButton("Close", 72f))
                    Close();
            }

            // Clamp window height to content — kills bottom dead space.
            if (Event.current.type == EventType.Repaint)
            {
                var last = GUILayoutUtility.GetLastRect();
                var needed = PadY + last.yMax + PadY;
                needed = Mathf.Clamp(needed, 480f, 900f);
                if (Mathf.Abs(position.height - needed) > 1.5f)
                {
                    var p = position;
                    p.height = needed;
                    position = p;
                    minSize = new Vector2(WindowWidth, needed);
                    maxSize = new Vector2(WindowWidth, needed);
                }
            }

            GUILayout.EndArea();
        }

        void DrawPanel(Rect rect)
        {
            GUI.DrawTexture(rect, _raiseTex, ScaleMode.StretchToFill);
            var line = PanelLine;
            EditorGUI.DrawRect(new Rect(rect.x, rect.y, rect.width, 1f), line);
            EditorGUI.DrawRect(new Rect(rect.x, rect.yMax - 1f, rect.width, 1f), line);
            EditorGUI.DrawRect(new Rect(rect.x, rect.y, 1f, rect.height), line);
            EditorGUI.DrawRect(new Rect(rect.xMax - 1f, rect.y, 1f, rect.height), line);
        }

        [MenuItem("Tools/Atlas VRFX/Studio Light 2.0/Show Welcome Window")]
        static void OpenFromMenu() => Open();
    }
}
#endif
