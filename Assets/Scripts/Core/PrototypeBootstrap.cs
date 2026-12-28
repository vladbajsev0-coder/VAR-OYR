using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace VarOyr
{
    public static class PrototypeBootstrap
    {
        private static bool built;
        private static GameObject root;
        private static Font font;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void StartPrototype()
        {
            Launch();
        }

        public static void Launch()
        {
            if (built) return;
            built = true;
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            QualitySettings.vSyncCount = 0;
            QualitySettings.antiAliasing = 2;
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            root = new GameObject("VAR_OYR_Prototype_Runtime");
            Object.DontDestroyOnLoad(root);
            ShowMenu();
        }

        private static void ClearWorld()
        {
            for (int i = root.transform.childCount - 1; i >= 0; i--)
                Object.Destroy(root.transform.GetChild(i).gameObject);
            foreach (var c in Object.FindObjectsOfType<Camera>()) Object.Destroy(c.gameObject);
            foreach (var e in Object.FindObjectsOfType<EventSystem>()) Object.Destroy(e.gameObject);
        }

        private static GameObject Make(string name, Vector3 pos, Vector3 scale, Color color, PrimitiveType type = PrimitiveType.Cube)
        {
            var g = GameObject.CreatePrimitive(type);
            g.name = name;
            g.transform.SetParent(root.transform, true);
            g.transform.position = pos;
            g.transform.localScale = scale;
            var r = g.GetComponent<Renderer>();
            // Pick a shader that matches the active render pipeline.
            Shader shader = GraphicsSettings.currentRenderPipeline == null
                ? Shader.Find("Standard")
                : Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Unlit/Color");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader != null)
            {
                var material = new Material(shader);
                if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
                if (material.HasProperty("_Color")) material.SetColor("_Color", color);
                r.material = material;
            }
            return g;
        }

        private static void MakeGunPart(Transform parent, string name, Vector3 localPos, Vector3 localScale, Color color)
        {
            var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPos;
            part.transform.localScale = localScale;
            var collider = part.GetComponent<Collider>();
            if (collider != null) Object.Destroy(collider);
            var renderer = part.GetComponent<Renderer>();
            Shader shader = GraphicsSettings.currentRenderPipeline == null
                ? Shader.Find("Standard")
                : Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Unlit/Color");
            if (shader != null)
            {
                var material = new Material(shader);
                if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
                if (material.HasProperty("_Color")) material.SetColor("_Color", color);
                renderer.material = material;
            }
        }

        private static Canvas MakeCanvas()
        {
            var go = new GameObject("Prototype UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(root.transform, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            es.transform.SetParent(root.transform, false);
            return canvas;
        }

        private static Text Label(Transform parent, string value, int size, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, TextAnchor align = TextAnchor.MiddleCenter)
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin; rt.anchorMax = anchorMax; rt.offsetMin = offsetMin; rt.offsetMax = offsetMax;
            var t = go.GetComponent<Text>();
            t.font = font; t.text = value; t.fontSize = size; t.color = color; t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

        private static Button MakeButton(Transform parent, string caption, Vector2 amin, Vector2 amax, Vector2 omin, Vector2 omax, Color color, UnityEngine.Events.UnityAction action)
        {
            var go = new GameObject(caption + " Button", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = amin; rt.anchorMax = amax; rt.offsetMin = omin; rt.offsetMax = omax;
            var image = go.GetComponent<Image>(); image.color = color;
            var button = go.GetComponent<Button>(); button.onClick.AddListener(action);
            Label(go.transform, caption,  thirtyTwo(), Color.white, Vector2.zero, Vector2.one, new Vector2(8, 4), new Vector2(-8, -4));
            return button;
        }

        private static int thirtyTwo() { return 32; }

        private static void ShowMenu()
        {
            ClearWorld();
            RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.62f);
            var camGo = new GameObject("Menu Camera", typeof(Camera));
            camGo.transform.SetParent(root.transform, false);
            camGo.transform.position = new Vector3(0, 2.2f, -7);
            camGo.transform.LookAt(new Vector3(0, 1.2f, 0));
            var cam = camGo.GetComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.035f, 0.05f, 0.075f); cam.fieldOfView = 55; cam.nearClipPlane = 0.1f; cam.farClipPlane = 500f;
            var lightGo = new GameObject("Key Light", typeof(Light)); lightGo.transform.SetParent(root.transform, false);
            lightGo.transform.rotation = Quaternion.Euler(45, -25, 0); lightGo.GetComponent<Light>().type = LightType.Directional;
            Make("Showcase Floor", new Vector3(0,-0.15f,0), new Vector3(12,0.3f,12), new Color(0.12f,0.15f,0.18f));
            var soldier = Make("Soldier Preview", new Vector3(0,1,0), new Vector3(0.65f,1.9f,0.4f), new Color(0.08f,0.1f,0.12f), PrimitiveType.Capsule);
            Make("Helmet", new Vector3(0,2.08f,0), new Vector3(0.58f,0.38f,0.48f), new Color(0.13f,0.16f,0.17f), PrimitiveType.Sphere);
            Make("Rifle Preview", new Vector3(0.48f,1.35f,0.22f), new Vector3(0.95f,0.12f,0.13f), new Color(0.025f,0.03f,0.035f));
            var canvas = MakeCanvas();
            Label(canvas.transform, "VAR OYR", 76, new Color(1f,0.48f,0.12f), new Vector2(0,0.78f), new Vector2(1,0.91f), Vector2.zero, Vector2.zero);
            Label(canvas.transform, "ANDROID FPS  •  PROTOTYPE 0.1", 23, Color.white, new Vector2(0,0.735f), new Vector2(1,0.79f), Vector2.zero, Vector2.zero);
            MakeButton(canvas.transform, "ИГРАТЬ", new Vector2(.12f,.29f), new Vector2(.88f,.37f), Vector2.zero, Vector2.zero, new Color(.92f,.30f,.07f), StartMatch);
            MakeButton(canvas.transform, "ТРЕНИРОВКА", new Vector2(.12f,.20f), new Vector2(.88f,.275f), Vector2.zero, Vector2.zero, new Color(.16f,.22f,.29f), StartMatch);
            Label(canvas.transform, "Первая тестовая сборка • управление пальцами", 20, new Color(.72f,.76f,.8f), new Vector2(.05f,.08f), new Vector2(.95f,.14f), Vector2.zero, Vector2.zero);
        }

        private static void StartMatch()
        {
            ClearWorld();
            RenderSettings.ambientLight = new Color(.65f,.65f,.65f);
            var lightGo = new GameObject("Arena Sun", typeof(Light)); lightGo.transform.SetParent(root.transform, false);
            lightGo.transform.rotation = Quaternion.Euler(50,-30,0); lightGo.GetComponent<Light>().type = LightType.Directional; lightGo.GetComponent<Light>().intensity = 1.2f;
            Make("Arena Ground", new Vector3(0,-.25f,0), new Vector3(34,.5f,34), new Color(.23f,.27f,.28f));
            Make("North Wall", new Vector3(0,2,16), new Vector3(34,4,.5f), new Color(.17f,.2f,.22f));
            Make("South Wall", new Vector3(0,2,-16), new Vector3(34,4,.5f), new Color(.17f,.2f,.22f));
            Make("East Wall", new Vector3(16,2,0), new Vector3(.5f,4,32), new Color(.17f,.2f,.22f));
            Make("West Wall", new Vector3(-16,2,0), new Vector3(.5f,4,32), new Color(.17f,.2f,.22f));
            for (int i=0;i<8;i++)
            {
                float x = (i%4)*5.5f-8.25f; float z = (i/4)*9f+1f;
                Make("Cover "+i, new Vector3(x,.75f,z), new Vector3(2.2f,1.5f,1.2f), new Color(.31f,.34f,.34f));
            }
            var player = new GameObject("Player"); player.transform.position = new Vector3(0,1, -10); player.transform.SetParent(root.transform,false);
            var body = player.AddComponent<CharacterController>(); body.height=1.8f; body.radius=.35f; body.center=Vector3.zero; body.stepOffset=.3f;
            var cameraGo = new GameObject("Player Camera",typeof(Camera)); cameraGo.transform.SetParent(player.transform,false); cameraGo.transform.localPosition=new Vector3(0,.65f,0);
            var camera = cameraGo.GetComponent<Camera>(); camera.clearFlags=CameraClearFlags.SolidColor; camera.backgroundColor=new Color(.25f,.34f,.42f); camera.fieldOfView=75; camera.nearClipPlane=.05f; camera.farClipPlane=500f;
            // Simple first-person rifle silhouette, parented to the camera.
            MakeGunPart(cameraGo.transform,"Rifle Body",new Vector3(.34f,-.27f,.62f),new Vector3(.18f,.16f,.62f),new Color(.075f,.085f,.09f));
            MakeGunPart(cameraGo.transform,"Rifle Barrel",new Vector3(.34f,-.23f,1.02f),new Vector3(.055f,.055f,.52f),new Color(.035f,.04f,.045f));
            MakeGunPart(cameraGo.transform,"Rifle Handguard",new Vector3(.34f,-.25f,.87f),new Vector3(.14f,.12f,.30f),new Color(.12f,.13f,.13f));
            MakeGunPart(cameraGo.transform,"Rifle Magazine",new Vector3(.34f,-.43f,.68f),new Vector3(.105f,.28f,.16f),new Color(.045f,.05f,.052f));
            MakeGunPart(cameraGo.transform,"Rifle Sight",new Vector3(.34f,-.15f,.63f),new Vector3(.07f,.07f,.12f),new Color(.025f,.03f,.03f));
            var controller = player.AddComponent<PrototypePlayer>(); controller.Initialize(camera, body);
            for (int i=0;i<5;i++)
            {
                var bot = Make("Training Bot "+(i+1), new Vector3((i-2)*3f,1,7f+(i%2)*2f), new Vector3(.8f,1.9f,.8f), new Color(.58f,.12f,.1f), PrimitiveType.Capsule);
                bot.AddComponent<PrototypeTarget>();
                bot.AddComponent<PrototypeBotAI>().Initialize(null, i);
            }
            var canvas=MakeCanvas();
            Label(canvas.transform,"VAR OYR  •  TRAINING",26,Color.white,new Vector2(.2f,.92f),new Vector2(.8f,.98f),Vector2.zero,Vector2.zero);
            Label(canvas.transform,"УНИЧТОЖАЙ БОТОВ • НЕ ДАЙ ИМ ПОДОЙТИ",16,Color.white,new Vector2(.05f,.87f),new Vector2(.95f,.92f),Vector2.zero,Vector2.zero);
            Label(canvas.transform,"+",52,Color.white,new Vector2(.46f,.47f),new Vector2(.54f,.53f),Vector2.zero,Vector2.zero);
            controller.SetHud(
                Label(canvas.transform,"HP 100",22,new Color(.35f,1f,.45f),new Vector2(.02f,.82f),new Vector2(.20f,.88f),Vector2.zero,Vector2.zero,TextAnchor.MiddleLeft),
                Label(canvas.transform,"AMMO 30 / 90",22,Color.white,new Vector2(.78f,.82f),new Vector2(.98f,.88f),Vector2.zero,Vector2.zero,TextAnchor.MiddleRight),
                Label(canvas.transform,"БОТЫ: 5",20,Color.white,new Vector2(.38f,.03f),new Vector2(.62f,.09f),Vector2.zero,Vector2.zero)
            );
            MakeButton(canvas.transform,"ОГОНЬ",new Vector2(.79f,.10f),new Vector2(.97f,.23f),Vector2.zero,Vector2.zero,new Color(.82f,.18f,.12f),controller.Fire);
            MakeButton(canvas.transform,"ПЕРЕЗАРЯДКА",new Vector2(.79f,.25f),new Vector2(.97f,.34f),Vector2.zero,Vector2.zero,new Color(.16f,.32f,.22f),controller.Reload);
            MakeButton(canvas.transform,"В МЕНЮ",new Vector2(.03f,.93f),new Vector2(.25f,.985f),Vector2.zero,Vector2.zero,new Color(.16f,.22f,.29f),ShowMenu);
            var stick = new GameObject("Move Stick",typeof(RectTransform),typeof(Image),typeof(PrototypeStick)); stick.transform.SetParent(canvas.transform,false);
            var srt=stick.GetComponent<RectTransform>(); srt.anchorMin=new Vector2(.06f,.08f); srt.anchorMax=new Vector2(.29f,.30f); srt.offsetMin=Vector2.zero; srt.offsetMax=Vector2.zero;
            stick.GetComponent<Image>().color=new Color(1,1,1,.16f);
            Label(stick.transform,"MOVE",18,Color.white,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
            var look = new GameObject("Look Zone",typeof(RectTransform),typeof(Image),typeof(PrototypeLookZone)); look.transform.SetParent(canvas.transform,false);
            var lrt=look.GetComponent<RectTransform>(); lrt.anchorMin=new Vector2(.42f,.18f); lrt.anchorMax=new Vector2(.98f,.85f); lrt.offsetMin=Vector2.zero; lrt.offsetMax=Vector2.zero;
            look.GetComponent<Image>().color=new Color(1,1,1,.001f);
            // Keep the transparent look surface behind fire/reload buttons so it cannot steal their taps.
            look.transform.SetAsFirstSibling();
            Label(canvas.transform,"ПОВОРОТ",15,new Color(1,1,1,.55f),new Vector2(.55f,.13f),new Vector2(.8f,.18f),Vector2.zero,Vector2.zero);
            controller.SetUI(canvas.transform);
        }
    }

    public sealed class PrototypeTarget : MonoBehaviour
    {
        public int hp=100;
        public void Hit()
        {
            hp-=34;
            if(hp<=0)
            {
                var p=Object.FindObjectOfType<PrototypePlayer>();
                if(p!=null) p.BotKilled();
                Destroy(gameObject);
            }
            else
            {
                var r=GetComponent<Renderer>();
                if(r) r.material.color=new Color(.9f,.35f,.08f);
            }
        }
    }

    public sealed class PrototypePlayer : MonoBehaviour
    {
        private Camera cam;
        private CharacterController cc;
        private PrototypeStick stick;
        private float pitch;
        private int health = 100;
        private int ammo = 30;
        private int reserveAmmo = 90;
        private float reloadUntil;
        private bool reloading;
        private Text healthText, ammoText, botsText;
        private int botsRemaining = 5;

        public void Initialize(Camera c, CharacterController controller) { cam=c; cc=controller; }
        public void SetUI(Transform canvas) { stick=canvas.GetComponentInChildren<PrototypeStick>(); }
        public void SetHud(Text hp, Text ammoLabel, Text botLabel)
        {
            healthText=hp; ammoText=ammoLabel; botsText=botLabel; UpdateHud();
            foreach (var bot in Object.FindObjectsOfType<PrototypeBotAI>()) bot.Initialize(this, bot.gameObject.GetInstanceID());
        }
        private void Update()
        {
            if(cc==null) return;
            if(reloading && Time.time>=reloadUntil)
            {
                int need=30-ammo, take=Mathf.Min(need,reserveAmmo);
                ammo+=take; reserveAmmo-=take; reloading=false; UpdateHud();
            }
            float x=Input.GetAxisRaw("Horizontal"), z=Input.GetAxisRaw("Vertical");
            if(stick!=null) { x=stick.Value.x; z=stick.Value.y; }
            Vector3 move=transform.right*x+transform.forward*z;
            if(move.sqrMagnitude>1) move.Normalize();
            cc.Move((move*5.2f+Vector3.down*2f)*Time.deltaTime);
            if(Input.GetMouseButton(0))
            {
                transform.Rotate(0,Input.GetAxis("Mouse X")*2.5f,0);
                pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*2f,-65,65);
                cam.transform.localEulerAngles=new Vector3(pitch,0,0);
            }
        }
        public void Look(Vector2 delta)
        {
            transform.Rotate(0,delta.x*.16f,0);
            pitch=Mathf.Clamp(pitch-delta.y*.16f,-70,70);
            cam.transform.localEulerAngles=new Vector3(pitch,0,0);
        }
        public void Fire()
        {
            if(cam==null || reloading || ammo<=0) { if(ammo<=0) Reload(); return; }
            ammo--; UpdateHud();
            if(Physics.Raycast(cam.transform.position,cam.transform.forward,out RaycastHit hit,85f))
            {
                var target=hit.collider.GetComponent<PrototypeTarget>();
                if(target) target.Hit();
            }
        }
        public void Reload()
        {
            if(reloading || ammo>=30 || reserveAmmo<=0) return;
            reloading=true; reloadUntil=Time.time+1.6f;
            if(ammoText!=null) ammoText.text="RELOADING...";
        }
        public void TakeDamage(int amount)
        {
            health=Mathf.Max(0,health-amount);
            if(health<=0)
            {
                health=100;
                transform.position=new Vector3(0,1,-10);
                transform.rotation=Quaternion.identity;
            }
            UpdateHud();
        }
        public void BotKilled()
        {
            botsRemaining=Mathf.Max(0,botsRemaining-1);
            if(botsText!=null) botsText.text="БОТЫ: "+botsRemaining;
        }
        private void UpdateHud()
        {
            if(healthText!=null) healthText.text="HP "+health;
            if(ammoText!=null) ammoText.text="AMMO "+ammo+" / "+reserveAmmo;
        }
    }

    public sealed class PrototypeBotAI : MonoBehaviour
    {
        private PrototypePlayer player;
        private float nextShot;
        private float strafeSeed;
        public void Initialize(PrototypePlayer target, int seed)
        {
            if(target!=null) player=target;
            strafeSeed=seed*.9f;
        }
        private void Start()
        {
            if(player==null) player=Object.FindObjectOfType<PrototypePlayer>();
        }
        private void Update()
        {
            if(player==null) { player=Object.FindObjectOfType<PrototypePlayer>(); return; }
            Vector3 delta=player.transform.position-transform.position;
            delta.y=0;
            float distance=delta.magnitude;
            if(distance>.01f)
            {
                Quaternion face=Quaternion.LookRotation(delta.normalized);
                transform.rotation=Quaternion.Slerp(transform.rotation,face,Time.deltaTime*3.2f);
            }
            if(distance>3.4f)
            {
                Vector3 side=transform.right*Mathf.Sin(Time.time*1.1f+strafeSeed)*.35f;
                transform.position+=((delta.normalized+side).normalized*1.15f*Time.deltaTime);
            }
            if(distance<18f && Time.time>=nextShot)
            {
                nextShot=Time.time+1.25f+Mathf.Repeat(strafeSeed,0.7f);
                if(Random.value<.58f) player.TakeDamage(7);
            }
        }
    }

    public sealed class PrototypeStick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        public Vector2 Value {get;private set;}
        private RectTransform rect;
        private void Awake(){rect=GetComponent<RectTransform>();}
        public void OnPointerDown(PointerEventData e){OnDrag(e);}
        public void OnDrag(PointerEventData e)
        {
            if(rect==null)rect=GetComponent<RectTransform>();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rect,e.position,e.pressEventCamera,out Vector2 p);
            Value=Vector2.ClampMagnitude(new Vector2(p.x/(rect.rect.width*.5f),p.y/(rect.rect.height*.5f)),1f);
        }
        public void OnPointerUp(PointerEventData e){Value=Vector2.zero;}
    }

    public sealed class PrototypeLookZone : MonoBehaviour, IPointerDownHandler, IDragHandler
    {
        private PrototypePlayer player;
        private Vector2 last;
        private void Start(){player=Object.FindObjectOfType<PrototypePlayer>();}
        public void OnPointerDown(PointerEventData e){last=e.position;}
        public void OnDrag(PointerEventData e){if(player!=null){Vector2 d=e.position-last;player.Look(d);last=e.position;}}
    }
}