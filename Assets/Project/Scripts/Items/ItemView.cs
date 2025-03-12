using LitMotion;
using LitMotion.Extensions;
using Project.Scripts.Configs;
using UnityEngine;

namespace Project.Scripts.Items
{
    public class ItemView : MonoBehaviour, IItemView
    {
        [SerializeField] private MeshRenderer _meshRenderer;
        [SerializeField] private Rigidbody _rigidBody;

        private MotionHandle _handle;
        
        public int EntityID { get; private set; }
        public string ItemID { get; private set; }

        public void Initialize(int entityID, string itemID)
        {
            EntityID = entityID;
            ItemID = itemID;
        }

        public void AttachToPoint(Transform point)
        {
            _rigidBody.isKinematic = true;

            var builder = LMotion.Create(transform.position, point.position, 0.5f);
            builder.WithEase(Ease.InCubic);
            _handle = builder.BindToPosition(transform);
            _handle.AddTo(this);
        }

        public void Detach()
        {
            _rigidBody.isKinematic = false;
            
            if(_handle.IsActive()) _handle.Cancel();
        }
    }

    public interface IItemView
    {
        public int EntityID { get; }
        public string ItemID { get; }

        public void AttachToPoint(Transform point);

        public void Detach();
    }
}