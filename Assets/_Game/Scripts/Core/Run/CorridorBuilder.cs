using UnityEngine;

namespace LastLantern.Core.Run
{
    /// <summary>
    /// Koridoru ve yağ şişelerini çalışma anında gri kutulardan üretir.
    /// Şişe yerleşimi CorridorConfig.seed ile belirlenir.
    /// </summary>
    public sealed class CorridorBuilder : MonoBehaviour
    {
        [SerializeField] private CorridorConfig config;

        private void Awake()
        {
            var geometry = new GameObject("Geometry").transform;
            geometry.SetParent(transform, false);
            BuildRooms(geometry);
            BuildDoorFrames(geometry);
            BuildEndCaps(geometry);
            StaticBatchingUtility.Combine(geometry.gameObject);

            var bottles = new GameObject("OilBottles").transform;
            bottles.SetParent(transform, false);
            BuildBottles(bottles);
        }

        private void BuildRooms(Transform parent)
        {
            float w = config.width, h = config.height, t = config.wallThickness, len = config.roomLength;
            var wallX = (w + t) * 0.5f;

            for (var i = 0; i < config.roomCount; i++)
            {
                var material = RoomMaterial(i);
                var z = (i + 0.5f) * len;
                var room = new GameObject($"Room_{i + 1}").transform;
                room.SetParent(parent, false);

                CreateBox(room, "Floor", new Vector3(0f, -t * 0.5f, z), new Vector3(w, t, len), material);
                CreateBox(room, "Ceiling", new Vector3(0f, h + t * 0.5f, z), new Vector3(w, t, len), material);
                CreateBox(room, "WallLeft", new Vector3(-wallX, h * 0.5f, z), new Vector3(t, h, len), material);
                CreateBox(room, "WallRight", new Vector3(wallX, h * 0.5f, z), new Vector3(t, h, len), material);
            }
        }

        private void BuildDoorFrames(Transform parent)
        {
            float w = config.width, h = config.height, d = config.doorFrameDepth;
            if (d <= 0f) return;

            var pillarX = (w - d) * 0.5f;
            for (var i = 1; i < config.roomCount; i++)
            {
                var z = i * config.roomLength;
                var frame = new GameObject($"DoorFrame_{i}").transform;
                frame.SetParent(parent, false);

                var material = config.doorFrameMaterial;
                CreateBox(frame, "PillarLeft", new Vector3(-pillarX, h * 0.5f, z), new Vector3(d, h, d), material);
                CreateBox(frame, "PillarRight", new Vector3(pillarX, h * 0.5f, z), new Vector3(d, h, d), material);
                CreateBox(frame, "Lintel", new Vector3(0f, h - d * 0.5f, z), new Vector3(w, d, d), material);
            }
        }

        private void BuildEndCaps(Transform parent)
        {
            float w = config.width, h = config.height, t = config.wallThickness;
            var size = new Vector3(w + 2f * t, h + 2f * t, t);
            var y = h * 0.5f;

            CreateBox(parent, "EndCapStart", new Vector3(0f, y, -t * 0.5f), size, RoomMaterial(0));
            CreateBox(parent, "EndCapEnd", new Vector3(0f, y, config.TotalLength + t * 0.5f), size,
                RoomMaterial(config.roomCount - 1));
        }

        private void BuildBottles(Transform parent)
        {
            var first = Mathf.Clamp(config.bottleFreeStartRooms, 0, config.roomCount);
            var candidates = config.roomCount - first;
            var count = Mathf.Min(config.bottleCount, candidates);
            if (count <= 0) return;

            var random = new System.Random(config.seed);
            var rooms = new int[candidates];
            for (var i = 0; i < candidates; i++) rooms[i] = first + i;

            // Fisher–Yates: ilk 'count' eleman, birbirinden farklı rastgele odalardır.
            for (var i = 0; i < count; i++)
            {
                var j = i + random.Next(candidates - i);
                (rooms[i], rooms[j]) = (rooms[j], rooms[i]);
            }

            for (var i = 0; i < count; i++)
            {
                var room = rooms[i];
                var z = (room + (float)random.NextDouble()) * config.roomLength;
                CreateBottle(parent, i, new Vector3(0f, config.bottleHeight, z));
            }
        }

        private void CreateBottle(Transform parent, int index, Vector3 position)
        {
            var bottle = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bottle.name = $"OilBottle_{index + 1}";
            bottle.transform.SetParent(parent, false);
            bottle.transform.localPosition = position;
            bottle.transform.localScale = Vector3.one * config.bottleDiameter;
            bottle.GetComponent<Renderer>().sharedMaterial = config.bottleMaterial;
            bottle.GetComponent<Collider>().isTrigger = true;
            bottle.AddComponent<OilBottle>();
        }

        private Material RoomMaterial(int roomIndex)
        {
            var materials = config.roomMaterials;
            if (materials == null || materials.Length == 0) return null;
            return materials[roomIndex % materials.Length];
        }

        private static void CreateBox(Transform parent, string name, Vector3 position, Vector3 size,
            Material material)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = position;
            box.transform.localScale = size;
            if (material != null) box.GetComponent<Renderer>().sharedMaterial = material;

            // Kahraman kinematik ilerler; duvarların fiziğe ihtiyacı yok.
            Destroy(box.GetComponent<Collider>());
        }
    }
}
