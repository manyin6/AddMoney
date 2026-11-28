using BepInEx;
using BepInEx.Configuration;
using UnityEngine;

namespace AddMoney
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class AddMoneyPlugin : BaseUnityPlugin
    {
        public const string PluginGuid = "yue.AddMoney";
        public const string PluginName = "AddMoney";
        public const string PluginVersion = "1.1.1";

        private const string FieldName = "AddMoneyAmount";

        private ConfigEntry<KeyCode> addKey;
        private ConfigEntry<int> amountK;

        private bool promptOpen;
        private bool focusField;
        private bool releaseGui;
        private string amountText = "500";
        private string statusText = "";
        private float cooldownUntil;
        private Font uiFont;
        private GUIStyle boxStyle;
        private GUIStyle titleStyle;
        private GUIStyle labelStyle;
        private GUIStyle fieldStyle;
        private GUIStyle buttonStyle;

        private void Awake()
        {
            addKey = Config.Bind(
                "General",
                "AddKey",
                KeyCode.F6,
                "打开加钱输入框。只有房主或单机能加钱。");
            amountK = Config.Bind(
                "General",
                "AmountK",
                500,
                "默认金额，单位 k$（500 = 50万）。输入框会记住上次确认的数字。");
            amountText = amountK.Value.ToString();
            Logger.LogInfo("AddMoney 1.1.1 loaded. Host/singleplayer press the add key, type k$, Enter to add.");
        }

        private void Update()
        {
            if (promptOpen && Input.GetKeyDown(KeyCode.Escape))
            {
                ClosePrompt();
                return;
            }

            if (!Input.GetKeyDown(addKey.Value))
            {
                return;
            }

            if (promptOpen)
            {
                ClosePrompt();
                return;
            }

            OpenPrompt();
        }

        private void OpenPrompt()
        {
            promptOpen = true;
            focusField = true;
            amountText = amountK.Value > 0 ? amountK.Value.ToString() : "500";
            statusText = CanAdd(out string reason) ? "" : reason;
        }

        private void ClosePrompt()
        {
            promptOpen = false;
            focusField = false;
            statusText = "";
            releaseGui = true;
        }

        private void OnGUI()
        {
            if (releaseGui)
            {
                GUI.FocusControl(null);
                GUIUtility.hotControl = 0;
                GUIUtility.keyboardControl = 0;
                releaseGui = false;
            }

            if (!promptOpen)
            {
                return;
            }

            EnsureStyles();
            HandlePromptKeys();

            float w = 420f;
            float h = 168f;
            var rect = new Rect((Screen.width - w) * 0.5f, Screen.height * 0.28f, w, h);
            GUI.Box(rect, GUIContent.none, boxStyle);

            GUI.Label(new Rect(rect.x + 18f, rect.y + 12f, w - 36f, 28f), "加钱（单位 k$）", titleStyle);
            GUI.Label(new Rect(rect.x + 18f, rect.y + 44f, w - 36f, 22f), "回车确认，Esc 取消。500 = 50万", labelStyle);

            GUI.SetNextControlName(FieldName);
            var fieldRect = new Rect(rect.x + 18f, rect.y + 72f, w - 36f, 32f);
            string typed = GUI.TextField(fieldRect, amountText ?? "", 9, fieldStyle);
            amountText = DigitsOnly(typed);

            if (focusField)
            {
                GUI.FocusControl(FieldName);
                focusField = false;
            }

            if (GUI.Button(new Rect(rect.x + 18f, rect.y + 116f, 120f, 32f), "确定", buttonStyle))
            {
                TryAdd();
            }

            if (GUI.Button(new Rect(rect.x + 148f, rect.y + 116f, 120f, 32f), "取消", buttonStyle))
            {
                ClosePrompt();
            }

            if (!string.IsNullOrEmpty(statusText))
            {
                GUI.Label(new Rect(rect.x + 276f, rect.y + 120f, w - 294f, 28f), statusText, labelStyle);
            }
        }

        private void HandlePromptKeys()
        {
            Event e = Event.current;
            if (e == null || e.type != EventType.KeyDown)
            {
                return;
            }

            if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter)
            {
                TryAdd();
                e.Use();
            }
            else if (e.keyCode == KeyCode.Escape)
            {
                ClosePrompt();
                e.Use();
            }
        }

        private void TryAdd()
        {
            if (Time.unscaledTime < cooldownUntil)
            {
                return;
            }

            if (!int.TryParse(amountText, out int add) || add <= 0)
            {
                statusText = "输入正整数";
                return;
            }

            if (!CanAdd(out string reason))
            {
                statusText = reason;
                Logger.LogInfo("AddMoney: " + reason);
                return;
            }

            amountK.Value = add;
            int before = SemiFunc.StatGetRunCurrency();
            int after = before + add;
            SemiFunc.StatSetRunCurrency(after);
            if (CurrencyUI.instance != null)
            {
                CurrencyUI.instance.FetchCurrency();
            }

            cooldownUntil = Time.unscaledTime + 0.4f;
            statusText = before + "k -> " + after + "k";
            Logger.LogInfo("AddMoney: " + statusText);
            ClosePrompt();
        }

        private static bool CanAdd(out string reason)
        {
            if (StatsManager.instance == null || RunManager.instance == null)
            {
                reason = "不在局内";
                return false;
            }

            if (!SemiFunc.IsMasterClientOrSingleplayer())
            {
                reason = "仅房主";
                return false;
            }

            reason = "";
            return true;
        }

        private static string DigitsOnly(string raw)
        {
            if (string.IsNullOrEmpty(raw))
            {
                return "";
            }

            var chars = new char[raw.Length];
            int n = 0;
            for (int i = 0; i < raw.Length; i++)
            {
                char c = raw[i];
                if (c >= '0' && c <= '9')
                {
                    chars[n++] = c;
                }
            }

            return n == 0 ? "" : new string(chars, 0, n);
        }

        private void EnsureStyles()
        {
            if (boxStyle != null)
            {
                return;
            }

            uiFont = Font.CreateDynamicFontFromOSFont(new[]
            {
                "Microsoft YaHei UI",
                "Microsoft YaHei",
                "SimHei"
            }, 16);

            boxStyle = new GUIStyle(GUI.skin.box)
            {
                normal = { background = Tex(new Color(0.08f, 0.09f, 0.11f, 0.92f)) }
            };
            titleStyle = Style(18, FontStyle.Bold, Color.white);
            labelStyle = Style(14, FontStyle.Normal, new Color(0.85f, 0.86f, 0.88f));
            fieldStyle = new GUIStyle(GUI.skin.textField)
            {
                font = uiFont,
                fontSize = 18,
                alignment = TextAnchor.MiddleLeft
            };
            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                font = uiFont,
                fontSize = 15,
                fontStyle = FontStyle.Bold
            };
        }

        private GUIStyle Style(int size, FontStyle weight, Color color)
        {
            return new GUIStyle(GUI.skin.label)
            {
                font = uiFont,
                fontSize = size,
                fontStyle = weight,
                alignment = TextAnchor.MiddleLeft,
                normal = { textColor = color }
            };
        }

        private static Texture2D Tex(Color color)
        {
            var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.SetPixel(0, 0, color);
            tex.Apply();
            return tex;
        }
    }
}
