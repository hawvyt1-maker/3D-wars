using UnityEngine;

namespace LastWarRunner
{
    public class GameJuice : MonoBehaviour
    {
        public static GameJuice Instance { get; private set; }

        FollowCamera _cam;
        float _shake;

        void Awake()
        {
            Instance = this;
            _cam = Object.FindAnyObjectByType<FollowCamera>();
        }

        void LateUpdate()
        {
            if (_shake <= 0f || _cam == null)
                return;

            _shake = Mathf.MoveTowards(_shake, 0f, Time.unscaledDeltaTime * 4f);
            float m = _shake * 0.18f;
            _cam.transform.position += new Vector3(
                Random.Range(-m, m),
                Random.Range(-m, m) * 0.5f,
                0f);
        }

        public void Shake(float amount = 1f)
        {
            _shake = Mathf.Max(_shake, amount);
        }

        public static void SpawnHitSparks(Vector3 pos)
        {
            for (int i = 0; i < 5; i++)
            {
                var p = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                p.name = "Spark";
                p.transform.position = pos + Random.insideUnitSphere * 0.2f;
                p.transform.localScale = Vector3.one * Random.Range(0.06f, 0.12f);
                Object.DestroyImmediate(p.GetComponent<Collider>());
                VisualStyle.Paint(p, VisualStyle.Gold, 0.8f, true);
                var fx = p.AddComponent<SparkBurst>();
                fx.Velocity = Random.insideUnitSphere * 4f + Vector3.up * 2f;
            }
        }

        public static void SpawnDeathPop(Vector3 pos, Color color)
        {
            Instance?.Shake(0.7f);
            for (int i = 0; i < 8; i++)
            {
                var p = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                p.transform.position = pos;
                p.transform.localScale = Vector3.one * Random.Range(0.1f, 0.2f);
                Object.DestroyImmediate(p.GetComponent<Collider>());
                VisualStyle.Paint(p, color, 0.5f, true);
                var fx = p.AddComponent<SparkBurst>();
                fx.Velocity = Random.insideUnitSphere * 5.5f + Vector3.up * 3f;
                fx.Life = 0.45f;
            }
        }

        public static void SpawnDamageText(Vector3 pos, int dmg)
        {
            var go = new GameObject("Dmg");
            go.transform.position = pos + Vector3.up * 1.5f;
            var tm = go.AddComponent<TextMesh>();
            tm.text = dmg.ToString();
            tm.fontSize = 64;
            tm.characterSize = 0.12f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = VisualStyle.Gold;
            tm.fontStyle = FontStyle.Bold;
            go.AddComponent<Billboard>();
            go.AddComponent<FloatFadeText>();
        }
    }

    public class SparkBurst : MonoBehaviour
    {
        public Vector3 Velocity;
        public float Life = 0.35f;
        float _t;

        void Update()
        {
            _t += Time.deltaTime;
            transform.position += Velocity * Time.deltaTime;
            Velocity += Vector3.down * 10f * Time.deltaTime;
            float k = 1f - _t / Life;
            transform.localScale *= 0.96f;
            if (k <= 0f)
                Destroy(gameObject);
        }
    }

    public class FloatFadeText : MonoBehaviour
    {
        float _t;
        TextMesh _tm;
        Color _c;

        void Awake()
        {
            _tm = GetComponent<TextMesh>();
            _c = _tm.color;
        }

        void Update()
        {
            _t += Time.deltaTime;
            transform.position += Vector3.up * 1.8f * Time.deltaTime;
            float a = 1f - _t / 0.7f;
            if (_tm != null)
            {
                _c.a = a;
                _tm.color = _c;
            }

            if (_t >= 0.7f)
                Destroy(gameObject);
        }
    }

    public class SpawnPopIn : MonoBehaviour
    {
        float _t;
        Vector3 _target;

        void Awake()
        {
            _target = transform.localScale;
            transform.localScale = Vector3.zero;
        }

        void Update()
        {
            _t += Time.deltaTime * 4f;
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(_t));
            // slight overshoot
            float s = k < 0.7f ? (k / 0.7f) * 1.15f : Mathf.Lerp(1.15f, 1f, (k - 0.7f) / 0.3f);
            transform.localScale = _target * s;
            if (_t >= 1f)
            {
                transform.localScale = _target;
                Destroy(this);
            }
        }
    }
}
