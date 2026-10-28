# Bounded decoded slice; enclosing FDE 4affe1..4b0efb; not a full function
  4b09ad:	48 8b 05 9c a8 9d 01 	mov    rax,QWORD PTR [rip+0x19da89c]        # 1e8b250
  4b09b4:	8b 48 04             	mov    ecx,DWORD PTR [rax+0x4]
  4b09b7:	48 8b 05 0a db 9d 01 	mov    rax,QWORD PTR [rip+0x19ddb0a]        # 1e8e4c8
  4b09be:	48 8b 80 a8 07 13 00 	mov    rax,QWORD PTR [rax+0x1307a8]
  4b09c5:	89 ce                	mov    esi,ecx
  4b09c7:	48 89 c7             	mov    rdi,rax
  4b09ca:	e8 d9 a5 00 00       	call   4bafa8
  4b09cf:	48 8d 3d ba d2 ea 00 	lea    rdi,[rip+0xead2ba]        # 135dc90
  4b09d6:	e8 8d b5 f9 ff       	call   44bf68
  4b09db:	48 8b 05 6e a8 9d 01 	mov    rax,QWORD PTR [rip+0x19da86e]        # 1e8b250
  4b09e2:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  4b09e5:	48 8b 05 64 a8 9d 01 	mov    rax,QWORD PTR [rip+0x19da864]        # 1e8b250
  4b09ec:	8b 00                	mov    eax,DWORD PTR [rax]
  4b09ee:	89 d1                	mov    ecx,edx
  4b09f0:	ba 08 07 00 00       	mov    edx,0x708
  4b09f5:	89 c6                	mov    esi,eax
  4b09f7:	48 8d 3d d2 d2 ea 00 	lea    rdi,[rip+0xead2d2]        # 135dcd0
  4b09fe:	b8 00 00 00 00       	mov    eax,0x0
  4b0a03:	e8 60 a4 f9 ff       	call   44ae68
  4b0a08:	48 8b 05 41 a8 9d 01 	mov    rax,QWORD PTR [rip+0x19da841]        # 1e8b250
  4b0a0f:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
  4b0a12:	48 8b 05 37 a8 9d 01 	mov    rax,QWORD PTR [rip+0x19da837]        # 1e8b250
  4b0a19:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4b0a1c:	89 c6                	mov    esi,eax
  4b0a1e:	48 8d 3d eb d2 ea 00 	lea    rdi,[rip+0xead2eb]        # 135dd10
  4b0a25:	b8 00 00 00 00       	mov    eax,0x0
  4b0a2a:	e8 39 a4 f9 ff       	call   44ae68
  4b0a2f:	48 8b 05 1a a8 9d 01 	mov    rax,QWORD PTR [rip+0x19da81a]        # 1e8b250
  4b0a36:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  4b0a39:	89 c6                	mov    esi,eax
  4b0a3b:	48 8d 3d f2 d2 ea 00 	lea    rdi,[rip+0xead2f2]        # 135dd34
  4b0a42:	b8 00 00 00 00       	mov    eax,0x0
  4b0a47:	e8 1c a4 f9 ff       	call   44ae68
  4b0a4c:	48 8d 3d 3d d2 ea 00 	lea    rdi,[rip+0xead23d]        # 135dc90
  4b0a53:	e8 10 b5 f9 ff       	call   44bf68
  4b0a58:	e8 f2 f4 ff ff       	call   4aff4f
  4b0a5d:	e8 61 2b 3f 00       	call   8a35c3
  4b0a62:	48 8b 05 cf a7 9d 01 	mov    rax,QWORD PTR [rip+0x19da7cf]        # 1e8b238
  4b0a69:	48 89 c7             	mov    rdi,rax
  4b0a6c:	e8 fb 41 32 00       	call   7d4c6c
  4b0a71:	48 8b 05 a0 a7 9d 01 	mov    rax,QWORD PTR [rip+0x19da7a0]        # 1e8b218
  4b0a78:	48 89 c7             	mov    rdi,rax
  4b0a7b:	e8 a2 67 05 00       	call   507222
  4b0a80:	e8 13 df ff ff       	call   4ae998
  4b0a85:	48 8d 35 c4 d2 ea 00 	lea    rsi,[rip+0xead2c4]        # 135dd50
  4b0a8c:	48 8b 05 25 d9 9d 01 	mov    rax,QWORD PTR [rip+0x19dd925]        # 1e8e3b8
  4b0a93:	48 89 c7             	mov    rdi,rax
  4b0a96:	e8 d3 f0 78 00       	call   c3fb6e
  4b0a9b:	85 c0                	test   eax,eax
  4b0a9d:	0f 94 c0             	sete   al
  4b0aa0:	84 c0                	test   al,al
