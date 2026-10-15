using Jianxia2.MobileWorldProtocol;

namespace Jianxia2.Client.Networking.OrdinaryObjects;

// Values must come from the actual Player/controller/spell state at this call.
// No default spell, ground, collision, or clock implementation is supplied.
public sealed record RemoteMotionConditions(bool OutOfMove, bool AutoPlayer,
    bool Stall, bool Meditation, bool Casting, bool SpellPrototypeFound,
    bool CastMovable, bool Mounted, bool HasSpell, bool Combo,
    bool MountCastable, bool MountNecessary, bool OnGround);

public interface IRemotePlayerMotionEnvironment
{
    Vector3f Position { get; }
    float RealtimeSinceStartupSeconds { get; }
    float RealDeltaTimeSeconds { get; } // AppGame.RealDeltaTime(), not an assumed fixed tick.
    RemoteMotionConditions ReadConditions();
    // Original Quaternion.AngleAxis(yaw, up) * forward; engine owns its rotation math.
    Vector3f ForwardFromYaw(float yawDegrees);
    void SetTransformPosition(Vector3f position); // Direct transform assignment, no ground query.
    // MovementComponent.GetCharacterControllerMove: temporary enabled controller,
    // Move(displacement), capture result, restore controller transform/enabled state.
    Vector3f GetCharacterControllerMove(Vector3f displacement);
    bool RaycastWalkableDown(Vector3f origin, float distance, out Vector3f hitPoint);
    // PlayerController.SetPosition includes its ground ray and water-height logic.
    void SetPlayerPosition(Vector3f position, bool checkPhysics);
    void SetDirectionYawImmediate(float yawDegrees);
    void SetDirectionForwardImmediate(Vector3f normalizedHorizontalDirection);
    void EnterRun();
    void EnterStand();
    void PlayMountRun();
    void PlayMountStand();
}

public readonly record struct RemoteMotionState(Vector3f SmoothPosition, float PredictionSeconds,
    bool InSmooth, Vector3f SpeedDirection, float Speed, float LastPacketSeconds,
    float MoveMaxSeconds, float FlyUpSpeed);

// Independent optional core; not installed into the current 47/48/49 presentation.
// Fixed jian2Code RemotePlayerComponent.cs, see accompanying source-line note.
public sealed class RecoveredRemotePlayerMotion
{
    private readonly IRemotePlayerMotionEnvironment _environment;
    private Vector3f _smoothPosition, _speedDirection;
    private float _prediction = 3f, _speed, _lastPacket, _moveMax, _flyUpSpeed;
    private bool _inSmooth;
    public RecoveredRemotePlayerMotion(IRemotePlayerMotionEnvironment environment)
    {
        _environment = environment ?? throw new ArgumentNullException(nameof(environment));
        // Constructor (398-400) followed by Awake (40-46), once per component.
        _prediction = 8f;
        _lastPacket = environment.RealtimeSinceStartupSeconds;
    }
    public RemoteMotionState State => new(_smoothPosition, _prediction, _inSmooth,
        _speedDirection, _speed, _lastPacket, _moveMax, _flyUpSpeed);
    public void StopMove(bool enterStand = false)
    {
        _inSmooth = false; _speed = 0f;
        if (enterStand) _environment.EnterStand();
    }
    public float GetYSpeed() => _environment.ReadConditions().OnGround ? 0f : _flyUpSpeed;

    // Handler 52 supplies the OUTER enterState. NetworkTransform.state/subState,
    // inner enterState/path/swimming are not consumed by PredictPosition.
    public void PredictMove(RemoteNetworkTransform transform, bool enterState)
    {
        ArgumentNullException.ThrowIfNull(transform);
        var condition = _environment.ReadConditions();
        if (condition.Casting && condition.SpellPrototypeFound && condition.CastMovable)
            enterState = false;
        if (transform.Speed != 0f || transform.SpeedY != 0f)
        {
            Vector3f position = transform.Position;
            Vector3f forward = _environment.ForwardFromYaw(transform.Rotation.Y);
            if (Magnitude(Sub(_environment.Position, position)) > 3f)
                _environment.SetTransformPosition(position);
            _smoothPosition = Add(position, Scale(forward, _prediction * transform.Speed));
            _flyUpSpeed = transform.SpeedY;
            _inSmooth = true;
            if (enterState && transform.SpeedY == 0f) _environment.EnterRun();
            else if (!enterState && condition.Casting && condition.Mounted) _environment.PlayMountRun();
        }
        else
        {
            _environment.SetPlayerPosition(transform.Position, true);
            _inSmooth = false; _speed = 0f;
            if (enterState)
            {
                _environment.EnterStand();
                if (condition.Mounted) _environment.PlayMountStand();
            }
        }
        UpdatePredictionTime(); // AFTER target used the old prediction.
    }

    public void NetEndMove(Vector3f position, float angleY, bool enterState)
    {
        _inSmooth = false; _speed = 0f;
        var condition = _environment.ReadConditions();
        bool combo = false;
        if (condition.HasSpell && condition.SpellPrototypeFound)
        {
            if (condition.Combo) combo = true;
            if (condition.Mounted && condition.MountCastable && condition.MountNecessary)
                _environment.PlayMountStand();
        }
        if (enterState && (!condition.Casting | combo)) _environment.EnterStand();
        _environment.SetPlayerPosition(position, true);
        _environment.SetDirectionYawImmediate(angleY);
        // Original does not clear PathMove, speed direction, or prediction history.
    }

    public void Update()
    {
        Vector3f previousPosition = _environment.Position;
        var condition = _environment.ReadConditions();
        if (condition.OutOfMove)
            StopMove(!(condition.AutoPlayer && (condition.Stall || condition.Meditation)));
        bool mayEnterState = true;
        if (condition.Casting)
        {
            if (!condition.SpellPrototypeFound || !condition.CastMovable) return;
            mayEnterState = false;
        }
        if (_inSmooth)
        {
            Vector3f difference = Sub(_smoothPosition, _environment.Position);
            _moveMax = 0.1f + _prediction + _environment.RealDeltaTimeSeconds;
            _speed = Magnitude(difference) / _moveMax;
            if (_speed == 10f) _moveMax = Magnitude(difference) / 5f;
            if (condition.OnGround & mayEnterState) _environment.EnterRun();
            _inSmooth = false;
        }
        if (_speed == 0f) return;
        _moveMax -= _environment.RealDeltaTimeSeconds;
        _speedDirection = Normalize(Sub(_smoothPosition, _environment.Position));
        Vector3f displacement = Scale(Scale(_speedDirection, _speed), _environment.RealDeltaTimeSeconds);
        float y = GetYSpeed() * _environment.RealDeltaTimeSeconds;
        displacement = Add(displacement, new(0f, y, 0f));
        if (condition.OnGround)
            _environment.SetTransformPosition(Add(_environment.Position, new(0f, 0.1f, 0f)));
        Vector3f result = _environment.GetCharacterControllerMove(displacement);
        if (_environment.RaycastWalkableDown(result, 0.3f, out var hit)) result = hit;
        _environment.SetPlayerPosition(result, condition.OnGround);
        if (Squared(Sub(_environment.Position, _smoothPosition)) >= Squared(Sub(_smoothPosition, previousPosition)))
        {
            _speed = 0f;
            if (condition.OnGround & mayEnterState) _environment.EnterStand();
        }
        if ((_moveMax < 0f) & mayEnterState)
        {
            _speed = 0f; _environment.EnterStand(); _speedDirection = default;
        }
        Vector3f horizontal = new(_speedDirection.X, 0f, _speedDirection.Z);
        // Unity Vector3 != compares squared distance against 1e-10.
        if (!(Squared(horizontal) < 9.99999944e-11f))
            _environment.SetDirectionForwardImmediate(Normalize(horizontal));
    }
    private void UpdatePredictionTime()
    {
        float now = _environment.RealtimeSinceStartupSeconds;
        if (now - _lastPacket > 1f || now - _lastPacket < 0.2f)
        { _lastPacket = now; return; }
        if (now - _lastPacket > _prediction) _prediction += 0.02f;
        else _prediction -= 0.02f;
        if (_prediction < 0.2f) _prediction = 0.2f;
        if (_prediction > 8.5f) _prediction = 8.5f;
        // Deliberately no lastPacket assignment in this original branch.
    }
    private static Vector3f Add(Vector3f a, Vector3f b) => new(a.X+b.X,a.Y+b.Y,a.Z+b.Z);
    private static Vector3f Sub(Vector3f a, Vector3f b) => new(a.X-b.X,a.Y-b.Y,a.Z-b.Z);
    private static Vector3f Scale(Vector3f a,float b) => new(a.X*b,a.Y*b,a.Z*b);
    private static float Squared(Vector3f v) => v.X*v.X+v.Y*v.Y+v.Z*v.Z;
    private static float Magnitude(Vector3f v) => MathF.Sqrt(Squared(v));
    private static Vector3f Normalize(Vector3f v)
    { float length=Magnitude(v); return length>1e-5f?new(v.X/length,v.Y/length,v.Z/length):default; }
    // UpdateFlying's gravity leaf is not called by original Update. It is NOT
    // silently added here; fly-state/effects lifecycle remains engine-owned.
}
