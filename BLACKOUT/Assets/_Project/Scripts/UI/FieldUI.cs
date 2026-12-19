using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace Blackout.UI
{
    // All screen-space coordinates use a 1280 by 720 safe frame and a top-left origin.
    public abstract class FieldUI : MonoBehaviour
    {
        protected Color Ink => new Color32(13,21,27,245);
        protected Color Slate => new Color32(36,50,58,250);
        protected Color Gold => new Color32(255,155,68,255);
        protected Color Mint => new Color32(137,220,197,255);
        protected Color Soft => new Color32(179,197,200,255);
        protected RectTransform root, modal;
        private Font face;
        protected Canvas canvas;
        protected virtual void Awake()
        {
            canvas = GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scale = GetComponent<CanvasScaler>();
            scale.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scale.referenceResolution = new Vector2(1280,720);
            scale.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            if (!GetComponent<GraphicRaycaster>()) gameObject.AddComponent<GraphicRaycaster>();
            if (!FindAnyObjectByType<EventSystem>())
                new GameObject("Input",typeof(EventSystem),typeof(InputSystemUIInputModule));
            face = UnityEngine.Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            root = Rect(transform,"Safe frame",0,0,1280,720);
            root.anchorMin = root.anchorMax = root.pivot = new Vector2(.5f,.5f);
            root.anchoredPosition = Vector2.zero;
        }

        protected RectTransform Rect(Transform parent,string label,float x,float y,float w,float h)
        {
            var rect = new GameObject(label,typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent,false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0,1);
            rect.anchoredPosition = new Vector2(x,-y);
            rect.sizeDelta = new Vector2(w,h);
            return rect;
        }
        protected RectTransform Box(Transform parent,float x,float y,float w,float h,Color color, bool block = false)
        {
            var r = Rect(parent,"Plate",x,y,w,h);
            var bg = r.gameObject.AddComponent<Image>();
            bg.color = color;
            bg.raycastTarget = block;
            return r;
        }
        protected Text Label(Transform parent,string value,float x,float y,float w,float h,int size,
            Color? color = null,bool bold = false,TextAnchor align = TextAnchor.MiddleLeft)
        {
            var t = Rect(parent,"Label",x,y,w,h).gameObject.AddComponent<Text>();
            t.font = face;
            t.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            t.fontSize = size;
            t.text = value;
            t.alignment = align;
            t.color = color ?? Color.white;
            t.raycastTarget = false;
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = Math.Min(13,size);
            t.resizeTextMaxSize = size;
            return t;
        }
        protected Button Key(Transform parent,string value,float x,float y,float w,float h,Action action,
            bool selected = false,int size = 18)
        {
            var r = Box(parent,x,y,w,h,selected ? Gold : Slate,true);
            r.name = value;
            var key = r.gameObject.AddComponent<Button>();
            key.targetGraphic = r.GetComponent<Image>();
            key.navigation = new Navigation { mode = Navigation.Mode.None };
            var colors = key.colors;
            colors.highlightedColor = new Color(1.28f,1.28f,1.28f);
            colors.pressedColor = new Color(.75f,.75f,.75f);
            key.colors = colors;
            key.onClick.AddListener(()=>action());
            Label(r,value,5,1,w-10,h-2,size,selected ? Ink : Color.white,true,TextAnchor.MiddleCenter);
            return key;
        }
        protected void CaptionControls(Action refresh, int top = 105)
        {
            string option = OpeningSettings.Captions == 0 ? "OFF" : OpeningSettings.Captions == 1 ? "ON" : "LARGE";
            Key(modal,"SUBTITLES    "+option,32,top,340,63,()=>
            {
                OpeningSettings.Captions = (OpeningSettings.Captions+1)%3;
                refresh();
            });
            Key(modal,"−",389,top,69,63,()=>{OpeningSettings.Volume -= 10; refresh();},false,26);
            Label(modal,"NARRATION   "+OpeningSettings.Volume+"%",461,top,266,63,19,null,true,TextAnchor.MiddleCenter);
            Key(modal,"+",732,top,69,63,()=>{OpeningSettings.Volume += 10; refresh();},false,26);
        }

        protected void Close()
        {
            if (!modal) return;
            var shade = modal.parent.gameObject;
            shade.SetActive(false);
            Destroy(shade);
            modal = null;
        }
        protected void Sheet(string title,Action dismiss)
        {
            Close();
            var shade = Box(root,-1300,-800,3880,2320,new Color(0.01f,0.03f,0.05f,0.67f),true);
            modal = Box(shade,1520,916,840,488,Ink,true);
            Box(modal,0,0,840,4,Gold);
            Label(modal,title,30,14,670,50,28,null,true);
            Key(modal,"CLOSE",695,13,120,48,dismiss);
        }
    }
}
