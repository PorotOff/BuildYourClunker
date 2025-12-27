using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class TwoNodesDetail : Detail
{
    private LengthChanger _lengthChanger = new LengthChanger();
    private BoxColliderScaler _boxColliderScaler = new BoxColliderScaler();
    private CenterPositioner _centerPositioner = new CenterPositioner();
    private BetweenPointsRotator _betweenPointsRotator = new BetweenPointsRotator();

    private BoxCollider2D _boxCollider;
    private SpriteRenderer _spriteRenderer;

    [field: SerializeField] public Node NodeB { get; private set; }

    [field: SerializeField, Min(0f)] public float MinLength { get; private set; } = 1f;
    [field: SerializeField, Min(0f)] public float MaxLength { get; private set; } = 3f;

    public float NodesDistance => (NodeA.transform.position - NodeB.transform.position).magnitude;

    private void Awake()
    {
        _boxCollider = GetComponent<BoxCollider2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        ChangeTransform();
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        base.OnPointerDown(eventData);
        NodeB.CarJoint.OnPointerDown(eventData);
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        base.OnPointerUp(eventData);
        NodeB.CarJoint.OnPointerUp(eventData);
    }

    public override void OnDrag(PointerEventData eventData)
    {
        base.OnDrag(eventData);
        NodeB.CarJoint.OnDrag(eventData);
    }

    private void ChangeTransform()
    {
        _centerPositioner.SetToCenter(transform, NodeA.transform.position, NodeB.transform.position);
        _boxColliderScaler.SetScale(_boxCollider, new Vector2(MinLength, MaxLength));
        _betweenPointsRotator.Rotate(transform, NodeA.transform.position, NodeB.transform.position);
        _lengthChanger.SetLength(_spriteRenderer, NodesDistance);
    }
}