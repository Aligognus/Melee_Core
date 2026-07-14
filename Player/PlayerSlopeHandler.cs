using UnityEngine;

public class PlayerSlopeHandler
{
    private readonly CharacterController controller;
    private readonly Transform transform;
    private readonly float slopeLimit;

    public PlayerSlopeHandler(CharacterController controller, Transform transform)
    {
        this.controller = controller;
        this.transform = transform;
        slopeLimit = controller.slopeLimit;
    }

    public bool OnSlope(out Vector3 slopeDirection, out float slopeAngle)
    {
        slopeDirection = Vector3.zero;
        slopeAngle = 0f;

        if (!Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down,
            out RaycastHit hit, 1.1f))
            return false;

        slopeAngle = Vector3.Angle(hit.normal, Vector3.up);
        slopeDirection = Vector3.ProjectOnPlane(Vector3.down, hit.normal).normalized;

        return slopeAngle > 0.1f;
    }

    public bool IsSteepSlope(float slopeAngle)
    {
        return slopeAngle > slopeLimit;
    }
}
