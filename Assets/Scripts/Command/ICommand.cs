using UnityEngine;

public interface ICommand
{
    public void Execute(GameObject actor);
}
public class MoveCommand : ICommand
{
    private readonly float moveSpeed;
    public Vector3 Direction { get; set; }

    public MoveCommand(float moveSpeed)
    {
        this.moveSpeed = moveSpeed;
    }

    public void Execute(GameObject actor)
    {
        if (actor.TryGetComponent<PlayerController>(out var controller))
        {
            controller.Move(Direction, moveSpeed);
        }
    }
}

// 2. 3D Jump Command
public class JumpCommand : ICommand
{
    public void Execute(GameObject actor)
    {
        if (actor.TryGetComponent<PlayerController>(out var controller))
        {
            controller.Jump();
        }
    }
}

public class LookCommand : ICommand
{
    private readonly float sensitivity;
    public Vector2 LookInput { get; set; }

    public LookCommand(float sensitivity)
    {
        this.sensitivity = sensitivity;
    }

    public void Execute(GameObject actor)
    {
        if (LookInput.sqrMagnitude < 0.0001f) return;

        if (actor.TryGetComponent<PlayerController>(out var controller))
        {
            controller.Look(LookInput * sensitivity);
        }
    }
}

public class ShootCommand : ICommand
{
    private readonly BulletFactory bulletFactory;
    private readonly Transform firePoint;
    private readonly Camera aimCamera;

    public ShootCommand(BulletFactory bulletFactory, Transform firePoint, Camera aimCamera)
    {
        this.bulletFactory = bulletFactory;
        this.firePoint = firePoint;
        this.aimCamera = aimCamera;
    }

    public void Execute(GameObject actor)
    {
        if (bulletFactory == null || firePoint == null || aimCamera == null) return;

        Vector3 Forward = aimCamera.transform.forward;
        Forward.y = 0f;

        if (Forward.sqrMagnitude > 0.001f)
        {
            actor.transform.rotation = Quaternion.LookRotation(Forward);
        }
        bulletFactory.create(firePoint.position, aimCamera.transform.forward);
    }
}
