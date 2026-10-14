using System.Collections.Generic;
using UnityEngine;

public class MoveInfo
{
	public ObjGUID playerGuid;

	public float x;

	public float y;

	public float z;

	public float o;

	public float speed;

	public List<Vector3> _movePath;

	public MoveInfo()
	{
		playerGuid = ObjGUID.ObjGUID_NULL;
		x = 0f;
		y = 0f;
		z = 0f;
		o = 0f;
		_movePath = new List<Vector3>();
		_movePath.Clear();
	}
}
