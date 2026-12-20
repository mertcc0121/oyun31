using System.Collections.Generic;
using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Core.Run
{
    /// <summary>
    /// Tek oda alanını gri kutulardan kurar. Kahraman z=0'da durur; her tur aynı alan
    /// başka bir malzemeyle yeniden kullanılır.
    /// </summary>
    public sealed class RoomArena : MonoBehaviour
    {
        [SerializeField] private ArenaConfig config;

        private readonly List<Renderer> _roomRenderers = new List<Renderer>();

        private void Awake()
        {
            float w = config.width, h = config.height, t = config.wallThickness;
            var length = config.frontLength + config.backLength;
            var z = (config.frontLength - config.backLength) * 0.5f;
            var wallX = (w + t) * 0.5f;

            Room("Floor", new Vector3(0f, -t * 0.5f, z), new Vector3(w, t, length));
            Room("Ceiling", new Vector3(0f, h + t * 0.5f, z), new Vector3(w, t, length));
            Room("WallLeft", new Vector3(-wallX, h * 0.5f, z), new Vector3(t, h, length));
            Room("WallRight", new Vector3(wallX, h * 0.5f, z), new Vector3(t, h, length));
            var cap = new Vector3(w + 2f * t, h + 2f * t, t);
            Room("WallFront", new Vector3(0f, h * 0.5f, config.frontLength + t * 0.5f), cap);
            Room("WallBack", new Vector3(0f, h * 0.5f, -config.backLength - t * 0.5f), cap);
            BuildDoorFrame();
            ApplyMaterial(0);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<TurnStarted>(OnTurnStarted);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<TurnStarted>(OnTurnStarted);
        }

        private void OnTurnStarted(TurnStarted evt)
        {
            ApplyMaterial(evt.Turn - 1);
        }

        private void ApplyMaterial(int index)
        {
            var materials = config.roomMaterials;
            if (materials == null || materials.Length == 0) return;
            var material = materials[index % materials.Length];
            foreach (var r in _roomRenderers) r.sharedMaterial = material;
        }

        private void BuildDoorFrame()
        {
            float w = config.width, h = config.height, d = config.doorFrameDepth;
            if (d <= 0f) return;

            var x = (w - d) * 0.5f;
            var zf = config.doorFrameZ;
            Box("DoorPillarLeft", new Vector3(-x, h * 0.5f, zf), new Vector3(d, h, d), config.doorFrameMaterial);
            Box("DoorPillarRight", new Vector3(x, h * 0.5f, zf), new Vector3(d, h, d), config.doorFrameMaterial);
            Box("DoorLintel", new Vector3(0f, h - d * 0.5f, zf), new Vector3(w, d, d), config.doorFrameMaterial);
        }

        private void Room(string name, Vector3 position, Vector3 size)
        {
            _roomRenderers.Add(Box(name, position, size, null));
        }

        private Renderer Box(string name, Vector3 position, Vector3 size, Material material)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(transform, false);
            box.transform.localPosition = position;
            box.transform.localScale = size;
            // Dokunma ışını yalnızca düşmanlara çarpsın; duvarlara collider gerekmez.
            Destroy(box.GetComponent<BoxCollider>());
            var renderer = box.GetComponent<Renderer>();
            if (material != null) renderer.sharedMaterial = material;
            return renderer;
        }
    }
}
