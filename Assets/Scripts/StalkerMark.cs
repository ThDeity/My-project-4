using UnityEngine;

public class StalkerMark : Bullet
{
    [SerializeField] private CatBandit _realOwner;

    public override void SetOwner(GameObject owner)
    {
        _realOwner = owner.GetComponent<CatBandit>();
        _owner = owner;
    }

    protected override void OnHit(IDamageable enemy, GameObject obj)
    {
        if (obj == _realOwner) return;

        _realOwner.SetCanTp(obj.transform);

        Destroy(gameObject);
    }
}
