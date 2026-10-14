using System.Collections.Generic;
using UnityEngine;

public class NetworkTransform
{
	public Vector3 positionS;

	public Vector3 position;

	public Vector3 rotation;

	public float speed;

	public float speedY;

	public int state;

	public int subState;

	public bool enterState = true;

	public bool isSwimming;

	public List<Vector3> path = new List<Vector3>();

	public Vector3 Position
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return position;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			position = value;
		}
	}

	public float AngleY
	{
		get
		{
			return rotation.y;
		}
		set
		{
			rotation.y = value;
		}
	}

	public Quaternion Rotation
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return Quaternion.AngleAxis(AngleY, Vector3.up);
		}
	}

	public float Speed
	{
		get
		{
			return speed;
		}
		set
		{
			speed = value;
		}
	}

	public float SpeedY
	{
		get
		{
			return speedY;
		}
		set
		{
			speedY = value;
		}
	}

	public bool IsValid()
	{
		if (!((double)speed > 0.0001))
		{
			return (double)speedY > 0.0001;
		}
		return true;
	}

	public void Reset()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		path.Clear();
		rotation = Vector3.zero;
		speed = 0f;
		speedY = 0f;
		position = Vector3.zero;
		state = 0;
		subState = 0;
		enterState = true;
	}

	public bool IsDifferent(Transform transform, float accuracy)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		float num = Vector3.Distance(position, transform.position);
		float num2 = AngleY - transform.localEulerAngles.y;
		if (!(num > accuracy))
		{
			return num2 > accuracy;
		}
		return true;
	}

	public static NetworkTransform FromTransform(bool bMoveStop, Hero hero)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		NetworkTransform networkTransform = new NetworkTransform();
		MovementComponent movementComponent = hero.Controller.m_MovementComponent;
		networkTransform.positionS = hero.Controller.PositionReal;
		networkTransform.position = new Vector3(movementComponent.m_MoveData.x, movementComponent.m_MoveData.y, movementComponent.m_MoveData.z);
		networkTransform.AngleY = movementComponent.m_MoveData.w;
		networkTransform.speedY = 0f;
		if ((Object)(object)movementComponent != (Object)null && !bMoveStop)
		{
			networkTransform.speed = movementComponent.GetRealSpeed();
		}
		else
		{
			networkTransform.speed = 0f;
			networkTransform.SpeedY = 0f;
		}
		return networkTransform;
	}

	public void FromNetPacket(NetPacket recvPacket)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		recvPacket.Read(out positionS);
		recvPacket.Read(out position);
		recvPacket.Read(out rotation);
		recvPacket.Read(out speed);
		recvPacket.Read(out speedY);
		recvPacket.Read(out state);
		recvPacket.Read(out subState);
		recvPacket.Read(out enterState);
		recvPacket.Read(out isSwimming);
		recvPacket.Read(out int value);
		for (int i = 0; i < value; i++)
		{
			recvPacket.Read(out Vector3 arg);
			path.Add(arg);
		}
	}

	public void ToNetPacket(NetPacket recvPacket)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		recvPacket.Write(positionS);
		recvPacket.Write(position);
		recvPacket.Write(rotation);
		recvPacket.Write(speed);
		recvPacket.Write(speedY);
		recvPacket.Write(state);
		recvPacket.Write(subState);
		recvPacket.Write(enterState);
		recvPacket.Write(isSwimming);
		recvPacket.Write(path.Count);
		for (int i = 0; i < path.Count; i++)
		{
			recvPacket.Write(path[i]);
		}
	}
}
