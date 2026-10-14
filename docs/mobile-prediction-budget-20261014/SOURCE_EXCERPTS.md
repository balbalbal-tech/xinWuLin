# Pinned original client source excerpts

Repository: balbalbal-tech/jian2Code; commit: 28a9d045635b830e32b03ef55364de13c1c4f6d8. Original line numbers follow; omitted intervals are not reproduced.

## MoveProver.cs:44–189
```csharp
44: 	public void SyncMoveSpeed(uint inst, float speed)
45: 	{
46: 		FlushAllPathFrags();
47: 		SpeedSyncInst = inst;
48: 		MoveSpeedReal = speed;
49: 	}
50: 
51: 	public void AppendPathFrag(Vector3 pos, Vector3 dir, float costTime)
52: 	{
53: 		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
54: 		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
55: 		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
56: 		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
57: 		m_allPathFrags.Add(new PathFrag
58: 		{
59: 			pos = pos,
60: 			dir = dir,
61: 			costTime = costTime
62: 		});
63: 	}
64: 
65: 	public void FlushAllPathFrags()
66: 	{
67: 		if (m_allPathFrags.Count != 0)
68: 		{
69: 			SendAllAllPathFrags();
70: 			m_allPathFrags.Clear();
71: 		}
72: 	}
73: 
74: 	private void SendAllAllPathFrags()
75: 	{
76: 		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
77: 		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
78: 		float num = 0f;
79: 		foreach (PathFrag allPathFrag in m_allPathFrags)
80: 		{
81: 			num += allPathFrag.costTime;
82: 		}
83: 		NetPacket netPacket = NetPacket.New(m_fragOpcode);
84: 		netPacket.Write(num);
85: 		netPacket.Write(MoveSpeedReal);
86: 		netPacket.Write(SpeedSyncInst);
87: 		foreach (PathFrag allPathFrag2 in m_allPathFrags)
88: 		{
89: 			netPacket.Write(allPathFrag2.pos);
90: 			netPacket.Write(allPathFrag2.dir);
91: 			netPacket.Write(allPathFrag2.costTime);
92: 		}
93: 		lock (this)
94: 		{
95: 			m_pSession.PushSendPacket(netPacket);
96: 		}
97: 		NetPacket.Drop(netPacket);
98: 	}
99: 
100: 	public bool GrapMoveOwnership4Frame()
101: 	{
102: 		if (m_lastFrameCount4Move != Time.frameCount)
103: 		{
104: 			m_lastFrameCount4Move = Time.frameCount;
105: 			return true;
106: 		}
107: 		return false;
108: 	}
109: 
110: 	public void SetServerSysTime(ulong t)
111: 	{
112: 		m_offsetServerSysTime = (long)t - (long)(MonotonicTime.realtimeSinceStartup * 1000f);
113: 		m_pThread.Start(m_cts.Token);
114: 	}
115: 
116: 	private ulong SyncServerSysTime()
117: 	{
118: 		m_lastSyncMoveTime = (ulong)(MonotonicTime.realtimeSinceStartup * 1000f);
119: 		return m_lastSyncMoveTime + (ulong)m_offsetServerSysTime;
120: 	}
121: 
122: 	private void SendSyncMoveTime(object state)
123: 	{
124: 		UnityHelper.LogInPackage("MoveProver_SendSyncMoveTime   ");
125: 		CancellationToken cancellationToken = (CancellationToken)state;
126: 		m_lastSyncMoveTime = (ulong)(MonotonicTime.realtimeSinceStartup * 1000f);
127: 		while (!cancellationToken.IsCancellationRequested)
128: 		{
129: 			ulong num = (ulong)(MonotonicTime.realtimeSinceStartup * 1000f) - m_lastSyncMoveTime;
130: 			if (num < 1000)
131: 			{
132: 				cancellationToken.WaitHandle.WaitOne((int)(1000 - num));
133: 				continue;
134: 			}
135: 			lock (this)
136: 			{
137: 				int lastframeCount;
138: 				float deltaTimeView;
139: 				float surplusTime;
140: 				do
141: 				{
142: 					lastframeCount = AppTime.Instance.lastframeCount;
143: 					deltaTimeView = AppTime.Instance.deltaTimeView;
144: 					surplusTime = AppTime.Instance.surplusTime;
145: 				}
146: 				while (lastframeCount != AppTime.Instance.lastframeCount);
147: 				NetPacket netPacket = NetPacket.New_safe(m_tickOpcode, 32);
148: 				netPacket.Write(Math.Min(deltaTimeView, 0.125f));
149: 				netPacket.Write(Math.Min(surplusTime, 0.125f));
150: 				netPacket.Write(SyncServerSysTime());
151: 				m_pSession.PushSendPacket(netPacket);
152: 				NetPacket.Drop_safe(netPacket);
153: 				UnityHelper.LogInPackage("MoveProver_SendSyncMoveTime  PushSendPacket");
154: 			}
155: 		}
156: 	}
157: 
158: 	public void Enable(Session pSession, int fragOpcode, int tickOpcode)
159: 	{
160: 		m_fragOpcode = fragOpcode;
161: 		m_tickOpcode = tickOpcode;
162: 		m_pSession = pSession;
163: 		m_pThread = new Thread(SendSyncMoveTime);
164: 		m_cts = new CancellationTokenSource();
165: 		MainThreadTaskInbox.Instance.Submit(delegate
166: 		{
167: 			m_co = X0.StartCoroutine(FlushAllPathFrags_co());
168: 		});
169: 	}
170: 
171: 	public void Disable()
172: 	{
173: 		m_cts.Cancel();
174: 		MainThreadTaskInbox.Instance.Submit(delegate
175: 		{
176: 			if (m_co != null)
177: 			{
178: 				X0.StopCoroutine(m_co);
179: 			}
180: 		});
181: 	}
182: 
183: 	private IEnumerator FlushAllPathFrags_co()
184: 	{
185: 		while (true)
186: 		{
187: 			yield return null;
188: 			FlushAllPathFrags();
189: 		}
```

## Hero.cs:576–599
```csharp
576: 	public override float GetMoveSpeed()
577: 	{
578: 		return MoveProver.Instance.MoveSpeedReal;
579: 	}
580: 
581: 	public override float GetMoveDeltaTime()
582: 	{
583: 		return Math.Min(base.GetMoveDeltaTime(), 0.125f);
584: 	}
585: 
586: 	public override bool HasMoveOwnership4Frame()
587: 	{
588: 		return MoveProver.Instance.GrapMoveOwnership4Frame();
589: 	}
590: 
591: 	public override bool CanSyncPosition2Server()
592: 	{
593: 		if (!GetAnimMoveComponent().IsNetAniming() && !GetSmoothMoveComponent().IsStopMove4NetMode())
594: 		{
595: 			return m_attachGuid == ObjGUID.ObjGUID_NULL;
596: 		}
597: 		return false;
598: 	}
599: 
```

## AppTime.cs:19–38
```csharp
19: 
20: 	public float deltaTime
21: 	{
22: 		get
23: 		{
24: 			if (m_lastFrameCount != Time.frameCount)
25: 			{
26: 				m_lastFrameCount = Time.frameCount;
27: 				float realtimeSinceStartup = MonotonicTime.realtimeSinceStartup;
28: 				m_deltaTime = realtimeSinceStartup - m_lastFameTime;
29: 				m_lastFameTime = realtimeSinceStartup;
30: 			}
31: 			return m_deltaTime;
32: 		}
33: 	}
34: 
35: 	public float surplusTime => MonotonicTime.realtimeSinceStartup - m_lastFameTime;
36: 
37: 	public int lastframeCount => m_lastFrameCount;
38: 
```

## AppGame.cs:440–444
```csharp
440: 	private void Update()
441: 	{
442: 		float deltaTime = AppTime.Instance.deltaTime;
443: 		UpdateFps();
444: 		UpdateTimeScale();
```

## AppGame.cs:501–510
```csharp
501: 		{
502: 			if (!m_bTimerScale)
503: 			{
504: 				return AppTime.Instance.deltaTime;
505: 			}
506: 			return Time.deltaTime;
507: 		}
508: 		return AppTime.Instance.deltaTime;
509: 	}
510: 
```

## Unit.cs:831–849
```csharp
831: 	public float UpdateTurnAndMove()
832: 	{
833: 		if (IsOutOfMove())
834: 		{
835: 			return 0f;
836: 		}
837: 		if (!CanSyncPosition2Server())
838: 		{
839: 			return 0f;
840: 		}
841: 		float availTime = GetMoveDeltaTime();
842: 		if (m_SmoothMoveComponent.IsSyncMove4NetMode())
843: 		{
844: 			m_SmoothMoveComponent.UpdateMove4Sync(ref availTime);
845: 		}
846: 		availTime = m_PathMoveComponent.UpdateTurn(availTime);
847: 		availTime = m_PathMoveComponent.UpdateMove(availTime);
848: 		m_isMoveDirty = true;
849: 		return availTime;
```

## Unit.cs:895–898
```csharp
895: 	public virtual float GetMoveDeltaTime()
896: 	{
897: 		return AppTime.Instance.deltaTime;
898: 	}
```

## Unit.cs:961–964
```csharp
961: 	public bool IsOutOfMove()
962: 	{
963: 		return HasOneOfFlag(13u, 117512160u);
964: 	}
```

## UnitController.cs:76–92
```csharp
76: 		base.Update();
77: 		Unit unit = GetLocatable<Unit>();
78: 		if (!unit.IsAnimMoveNetMoving() && !unit.IsDead())
79: 		{
80: 			if (unit.IsPathMoveMovingOrTurning() && unit.HasMoveOwnership4Frame())
81: 			{
82: 				unit.UpdateTurnAndMove();
83: 			}
84: 		}
85: 		else if (unit.IsAnimMoveMoving())
86: 		{
87: 			unit.UpdateAnimMove();
88: 		}
89: 		if (unit.IsSmoothStopMove4NetMoving())
90: 		{
91: 			unit.UpdateSmoothMove4Stop();
92: 		}
```

## HeroController.cs:63–68
```csharp
63: 		PathMoveComponent pathMoveComponent3 = base.MyHero.GetPathMoveComponent();
64: 		pathMoveComponent3.OnFirstMoveFinished = (Action<bool>)Delegate.Combine(pathMoveComponent3.OnFirstMoveFinished, new Action<bool>(AutoWay.OnPathMoveFinished));
65: 		PathMoveComponent pathMoveComponent4 = base.MyHero.GetPathMoveComponent();
66: 		pathMoveComponent4.OnPartMove = (Action<Vector3, Vector3, float>)Delegate.Combine(pathMoveComponent4.OnPartMove, new Action<Vector3, Vector3, float>(AutoWay.OnAutoWayPartMove));
67: 		PathMoveComponent pathMoveComponent5 = base.MyHero.GetPathMoveComponent();
68: 		pathMoveComponent5.SubPathTraverser = (Func<Vector3, Vector3, bool>)Delegate.Combine(pathMoveComponent5.SubPathTraverser, new Func<Vector3, Vector3, bool>(AutoWay.TraverseOffMeshLink));
```

## HeroController.cs:100–103
```csharp
100: 		pathMoveComponent3.OnFirstMoveFinished = (Action<bool>)Delegate.Remove(pathMoveComponent3.OnFirstMoveFinished, new Action<bool>(AutoWay.OnPathMoveFinished));
101: 		PathMoveComponent pathMoveComponent4 = base.MyHero.GetPathMoveComponent();
102: 		pathMoveComponent4.OnPartMove = (Action<Vector3, Vector3, float>)Delegate.Remove(pathMoveComponent4.OnPartMove, new Action<Vector3, Vector3, float>(AutoWay.OnAutoWayPartMove));
103: 		PathMoveComponent pathMoveComponent5 = base.MyHero.GetPathMoveComponent();
```

## MovementComponent.cs:333–399
```csharp
333: 		{
334: 			if (m_eMoveMethod == MOVE_MEHTOD.CHAR_NAV)
335: 			{
336: 				Vector3 val = m_moveDis;
337: 				val.y = 0f;
338: 				((Vector3)(ref val)).Normalize();
339: 				val *= CURRENT_DELTA_TIME * m_PlayerController.GetRealSpeed();
340: 				_UpdateMove(val);
341: 				m_moveDis = Vector3.zero;
342: 				return;
343: 			}
344: 			Player locatable = m_PlayerController.GetLocatable<Player>();
345: 			if (!locatable.HasMoveOwnership4Frame() || !locatable.CanSyncPosition2Server() || locatable.IsOutOfMove())
346: 			{
347: 				return;
348: 			}
349: 			if (locatable.IsType(ObjectDef.OBJECT_TYPE.TYPE_HERO))
350: 			{
351: 				if (AutoCombat.Instance.mAutoCombat)
352: 				{
353: 					AutoCombat.Instance.mAutoCombatStop = true;
354: 				}
355: 				if (m_PlayerController.IsCastingSpell())
356: 				{
357: 					uint nSpellId = locatable.m_nSpellId;
358: 					if (nSpellId != 0 && SpellMgr.Instance.GetSpellPrototype(nSpellId, out var pSpellProto) && !pSpellProto.siInfo.spellFlags.isCastMovable && m_moveDis != Vector3.zero)
359: 					{
360: 						m_moveDis = Vector3.zero;
361: 					}
362: 				}
363: 			}
364: 			float moveDeltaTime = locatable.GetMoveDeltaTime();
365: 			Vector3 moveDist = m_moveDis * moveDeltaTime;
366: 			_UpdateMove(moveDist);
367: 			if (locatable.IsType(ObjectDef.OBJECT_TYPE.TYPE_HERO))
368: 			{
369: 				if (!m_PlayerController.IsCastingSpell() && m_PlayerController.m_AnimationComponent.isAllStandState() && !m_PlayerController.m_AnimationComponent.IsMovingAnimState())
370: 				{
371: 					m_PlayerController.m_AnimationComponent.EnterState(STATE_ID.Run);
372: 				}
373: 				MoveProver.Instance.AppendPathFrag(m_PlayerController.PositionReal, m_PlayerController.DirectionReal, moveDeltaTime);
374: 			}
375: 		}
376: 		else
377: 		{
378: 			Player locatable2 = m_PlayerController.GetLocatable<Player>();
379: 			if (locatable2.HasMoveOwnership4Frame() && locatable2.CanSyncPosition2Server() && !locatable2.IsOutOfMove() && locatable2.IsType(ObjectDef.OBJECT_TYPE.TYPE_HERO) && AutoCombat.Instance.mAutoCombat && AutoCombat.Instance.mAutoCombatStop)
380: 			{
381: 				AutoCombat.Instance.mAutoCombatStop = false;
382: 				AutoCombat.Instance.SetautoCombatPos();
383: 			}
384: 		}
385: 	}
386: 
387: 	public void RefreshSpeed(float speed)
388: 	{
389: 		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
390: 		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
391: 		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
392: 		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
393: 		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
394: 		if (m_moveDis != Vector3.zero)
395: 		{
396: 			m_moveDis = ((Vector3)(ref m_moveDis)).normalized * speed;
397: 		}
398: 	}
399: 
```

## PathMoveComponent.cs:234–318
```csharp
234: 		if (!IsMoving() || IsTurning())
235: 		{
236: 			return availTime;
237: 		}
238: 		float moveSpeed = m_pOwner.GetMoveSpeed();
239: 		if (moveSpeed <= 0.01f)
240: 		{
241: 			return availTime;
242: 		}
243: 		Func<bool> func = () => m_keepDist > 0f && m_iStartPathCount + m_fMovePath.Count == m_iMovePathCount + 1;
244: 		Func<Vector3, float> func2 = delegate(Vector3 tgtDir)
245: 		{
246: 			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
247: 			StartTurnByMoving(tgtDir);
248: 			return UpdateTurn(availTime);
249: 		};
250: 		float arg = 0f;
251: 		bool flag = IsFacePos();
252: 		while (availTime > 0f && m_iMovePathCount < m_iStartPathCount + m_fMovePath.Count)
253: 		{
254: 			Vector3 val = m_fMovePath[(int)(m_iMovePathCount - m_iStartPathCount)];
255: 			Vector3 arg2 = val - m_pOwner.GetNetPosition();
256: 			if (((Vector3)(ref arg2)).sqrMagnitude < 1E-06f)
257: 			{
258: 				m_pOwner.SetNetPosition(val);
259: 				m_iMovePathCount++;
260: 				m_isNewSubPath = true;
261: 				availTime -= (arg = ((Vector3)(ref arg2)).magnitude / moveSpeed);
262: 				OnPartMove?.Invoke(m_pOwner.GetNetPosition(), m_pOwner.GetNetDirection(), arg);
263: 				continue;
264: 			}
265: 			if (!flag && (availTime = func2(arg2)) <= 0f)
266: 			{
267: 				break;
268: 			}
269: 			if (m_isNewSubPath)
270: 			{
271: 				m_isNewSubPath = false;
272: 				if (SubPathTraverser != null && SubPathTraverser(m_pOwner.GetNetPosition(), val))
273: 				{
274: 					break;
275: 				}
276: 			}
277: 			bool flag2 = func();
278: 			float num = 0f;
279: 			if (flag2)
280: 			{
281: 				Vector3 val2 = m_tgtPos - m_pOwner.GetNetPosition();
282: 				num = ((Vector3)(ref val2)).magnitude;
283: 			}
284: 			float magnitude = ((Vector3)(ref arg2)).magnitude;
285: 			float num2 = moveSpeed * availTime;
286: 			Vector3 normalized = ((Vector3)(ref arg2)).normalized;
287: 			if (num2 < magnitude && (!flag2 || num2 < num - m_keepDist))
288: 			{
289: 				m_pOwner.ApplyNetDeltaPosition(normalized * num2);
290: 				availTime -= (arg = availTime);
291: 			}
292: 			else
293: 			{
294: 				if (flag2)
295: 				{
296: 					if (num > m_keepDist)
297: 					{
298: 						float num3 = Mathf.Min(num - m_keepDist, Mathf.Min(magnitude, num2));
299: 						m_pOwner.ApplyNetDeltaPosition(normalized * num3);
300: 						availTime -= (arg = num3 / moveSpeed);
301: 					}
302: 				}
303: 				else
304: 				{
305: 					m_pOwner.SetNetPosition(val);
306: 					availTime -= (arg = magnitude / moveSpeed);
307: 				}
308: 				m_iMovePathCount++;
309: 				m_isNewSubPath = true;
310: 			}
311: 			OnPartMove?.Invoke(m_pOwner.GetNetPosition(), m_pOwner.GetNetDirection(), arg);
312: 		}
313: 		if (flag)
314: 		{
315: 			m_pOwner.SetNetDirection(m_facePos - m_pOwner.GetNetPosition());
316: 			OnPartMove?.Invoke(m_pOwner.GetNetPosition(), m_pOwner.GetNetDirection(), 0f);
317: 		}
318: 		if (m_iMovePathCount >= m_iStartPathCount + m_fMovePath.Count)
```

## AutoWay.cs:60–65
```csharp
60: 	public static void OnAutoWayPartMove(Vector3 pos, Vector3 dir, float costTime)
61: 	{
62: 		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
63: 		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
64: 		MoveProver.Instance.AppendPathFrag(pos, dir, costTime);
65: 	}
```

## GameSessionHandler.cs:366–371
```csharp
366: 	private SessionHandleStatus HandleSyncMoveTime(NetPacket pck)
367: 	{
368: 		pck.Read(out ulong value);
369: 		MoveProver.Instance.SetServerSysTime(value);
370: 		return SessionHandleStatus.SessionHandleSuccess;
371: 	}
```

## GameSessionHandler.cs:3427–3436
```csharp
3427: 	private SessionHandleStatus HandleMoveSpeedSync(NetPacket pck)
3428: 	{
3429: 		pck.Read(out uint value);
3430: 		pck.Read(out uint value2);
3431: 		pck.Read(out float value3);
3432: 		MoveProver.Instance.SyncMoveSpeed(value, value3);
3433: 		Hero.Instance.Controller.m_MovementComponent.RefreshSpeed(value3);
3434: 		GameSession.Instance.SendMoveSpeedSyncResp(value, value2);
3435: 		return SessionHandleStatus.SessionHandleSuccess;
3436: 	}
```

## GameSessionHandler.cs:4391–4391
```csharp
4391: 		handlers_[6] = HandleSyncMoveTime;
```

## GameSessionHandler.cs:4417–4417
```csharp
4417: 		handlers_[56] = HandleMoveSpeedSync;
```

## GameSession.cs:1791–1874
```csharp
1791: 	public void SendHeroMovePathStart()
1792: 	{
1793: 		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
1794: 		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
1795: 		MoveProver.Instance.FlushAllPathFrags();
1796: 		NetPacket netPacket = NetPacket.New(47);
1797: 		netPacket.Write(MoveProver.Instance.SpeedSyncInst);
1798: 		netPacket.Write(Hero.Instance.GetNetPosition());
1799: 		netPacket.Write(Hero.Instance.GetNetDirection());
1800: 		Hero.Instance.GetPathMoveComponent().WriteToCreateUpdateMovePacket4Hero(netPacket);
1801: 		SendAndDropNetPacket(netPacket);
1802: 	}
1803: 
1804: 	public void SendHeroMovePathSync()
1805: 	{
1806: 		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
1807: 		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
1808: 		MoveProver.Instance.FlushAllPathFrags();
1809: 		NetPacket netPacket = NetPacket.New(48);
1810: 		netPacket.Write(MoveProver.Instance.SpeedSyncInst);
1811: 		netPacket.Write(Hero.Instance.GetNetPosition());
1812: 		netPacket.Write(Hero.Instance.GetNetDirection());
1813: 		netPacket.Write(Hero.Instance.GetPathMoveComponent().GetMovePathCount());
1814: 		SendAndDropNetPacket(netPacket);
1815: 	}
1816: 
1817: 	public void SendHeroMovePathStop(bool isKeepServerMoving)
1818: 	{
1819: 		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
1820: 		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
1821: 		MoveProver.Instance.FlushAllPathFrags();
1822: 		NetPacket netPacket = NetPacket.New(49);
1823: 		netPacket.Write(MoveProver.Instance.SpeedSyncInst);
1824: 		netPacket.Write(Hero.Instance.GetNetPosition());
1825: 		netPacket.Write(Hero.Instance.GetNetDirection());
1826: 		netPacket.Write(isKeepServerMoving);
1827: 		SendAndDropNetPacket(netPacket);
1828: 	}
1829: 
1830: 	public void SendPlayerFlyState(int state, int subState)
1831: 	{
1832: 		NetPacket netPacket = NetPacket.New(50);
1833: 		netPacket.Write(state);
1834: 		netPacket.Write(subState);
1835: 		SendAndDropNetPacket(netPacket);
1836: 	}
1837: 
1838: 	public void SendPlayerTurn()
1839: 	{
1840: 		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
1841: 		MoveProver.Instance.FlushAllPathFrags();
1842: 		NetPacket netPacket = NetPacket.New(51);
1843: 		netPacket.Write(MoveProver.Instance.SpeedSyncInst);
1844: 		netPacket.Write(Hero.Instance.Controller.m_MeshObject.transform.localEulerAngles.y);
1845: 		SendAndDropNetPacket(netPacket);
1846: 	}
1847: 
1848: 	public void SendPlayerMovementSync(bool bMoveStop, bool enterState)
1849: 	{
1850: 		MoveProver.Instance.FlushAllPathFrags();
1851: 		NetPacket netPacket = NetPacket.New(52);
1852: 		netPacket.Write(MoveProver.Instance.SpeedSyncInst);
1853: 		NetworkTransform.FromTransform(bMoveStop, Hero.Instance).ToNetPacket(netPacket);
1854: 		netPacket.Write(enterState);
1855: 		SendAndDropNetPacket(netPacket);
1856: 	}
1857: 
1858: 	public void SendPlayerMovementStop(bool enterState)
1859: 	{
1860: 		MoveProver.Instance.FlushAllPathFrags();
1861: 		NetPacket netPacket = NetPacket.New(53);
1862: 		netPacket.Write(MoveProver.Instance.SpeedSyncInst);
1863: 		NetworkPosition.FromTransform(Hero.Instance).ToNetPacket(netPacket);
1864: 		netPacket.Write(enterState);
1865: 		SendAndDropNetPacket(netPacket);
1866: 	}
1867: 
1868: 	public void SendMoveSpeedSyncResp(uint inst, uint key)
1869: 	{
1870: 		NetPacket netPacket = NetPacket.New(57);
1871: 		netPacket.Write(inst);
1872: 		netPacket.Write(key);
1873: 		SendAndDropNetPacket(netPacket);
1874: 	}
```

## GameSession.cs:1960–1964
```csharp
1960: 	public override void OnConnected(string host, int port)
1961: 	{
1962: 		base.OnConnected(host, port);
1963: 		UnityHelper.LogInPackage("GameSession_OnConnected  ");
1964: 		MoveProver.Instance.Enable(Instance, 54, 7);
```

## NetBuffer.cs:126–133
```csharp
126: 	{
127: 		InternalWriteByte((byte)(value ? 1u : 0u));
128: 	}
129: 
130: 	public unsafe void Write(float value)
131: 	{
132: 		InternalWrite(&value, 4);
133: 	}
```

## NetBuffer.cs:161–168
```csharp
161: 	{
162: 		InternalWrite(&value, 4);
163: 	}
164: 
165: 	public unsafe void Write(uint value)
166: 	{
167: 		InternalWrite(&value, 4);
168: 	}
```

## NetBuffer.cs:339–347
```csharp
339: 	public void Write(Vector3 arg)
340: 	{
341: 		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
342: 		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
343: 		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
344: 		Write(arg.x);
345: 		Write(arg.y);
346: 		Write(arg.z);
347: 	}
```
