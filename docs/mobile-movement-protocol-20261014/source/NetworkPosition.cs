using UnityEngine;

public struct NetworkPosition
{
	public Vector3 positionS;

	public Vector3 position;

	public float angleY;

	public void FromNetPacket(NetPacket recvPacket)
	{
		recvPacket.Read(out positionS);
		recvPacket.Read(out position);
		recvPacket.Read(out angleY);
	}

	public void ToNetPacket(NetPacket recvPacket)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		recvPacket.Write(positionS);
		recvPacket.Write(position);
		recvPacket.Write(angleY);
	}

	public static NetworkPosition FromTransform(Hero hero)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		NetworkPosition result = default(NetworkPosition);
		MovementComponent movementComponent = hero.Controller.m_MovementComponent;
		result.positionS = hero.Controller.PositionReal;
		result.position = new Vector3(((Vector4)(ref movementComponent.m_MoveData))[0], ((Vector4)(ref movementComponent.m_MoveData))[1], ((Vector4)(ref movementComponent.m_MoveData))[2]);
		Quaternion rotation = hero.Controller.m_MeshObject.transform.rotation;
		result.angleY = ((Quaternion)(ref rotation)).eulerAngles.y;
		return result;
	}

	public static NetworkPosition FromTransform(Transform tf)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		NetworkPosition result = new NetworkPosition
		{
			position = tf.position
		};
		Quaternion rotation = tf.rotation;
		result.angleY = ((Quaternion)(ref rotation)).eulerAngles.y;
		return result;
	}
}
