Disassembly of section .text:

00000000004a73f6:
  4a73f6:	55                   	push   rbp
  4a73f7:	48 89 e5             	mov    rbp,rsp
  4a73fa:	89 7d dc             	mov    DWORD PTR [rbp-0x24],edi
  4a73fd:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  4a7401:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  4a7405:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  4a740c:	48 c7 45 f0 00 00 00 	mov    QWORD PTR [rbp-0x10],0x0
  4a7413:	00 
  4a7414:	48 c7 45 f8 00 00 00 	mov    QWORD PTR [rbp-0x8],0x0
  4a741b:	00 
  4a741c:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  4a7421:	0f 84 cf 00 00 00    	je     4a74f6
  4a7427:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  4a742c:	0f 84 c4 00 00 00    	je     4a74f6
  4a7432:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  4a7435:	83 c0 01             	add    eax,0x1
  4a7438:	83 f8 04             	cmp    eax,0x4
  4a743b:	0f 87 b4 00 00 00    	ja     4a74f5
  4a7441:	89 c0                	mov    eax,eax
  4a7443:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  4a744a:	00 
  4a744b:	48 8d 05 62 5b eb 00 	lea    rax,[rip+0xeb5b62]        # 135cfb4
  4a7452:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  4a7455:	48 63 d0             	movsxd rdx,eax
  4a7458:	48 8d 05 55 5b eb 00 	lea    rax,[rip+0xeb5b55]        # 135cfb4
  4a745f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  4a7463:	ff e0                	jmp    rax
  4a7465:	48 c7 45 f0 00 00 00 	mov    QWORD PTR [rbp-0x10],0x0
  4a746c:	00 
  4a746d:	48 c7 45 f8 00 00 00 	mov    QWORD PTR [rbp-0x8],0x0
  4a7474:	00 
  4a7475:	eb 5f                	jmp    4a74d6
  4a7477:	48 8b 05 ea 27 9e 01 	mov    rax,QWORD PTR [rip+0x19e27ea]        # 1e89c68
  4a747e:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  4a7482:	48 8b 05 6f 6f 9e 01 	mov    rax,QWORD PTR [rip+0x19e6f6f]        # 1e8e3f8
  4a7489:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  4a748d:	eb 47                	jmp    4a74d6
  4a748f:	48 8b 05 a2 6a 9e 01 	mov    rax,QWORD PTR [rip+0x19e6aa2]        # 1e8df38
  4a7496:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  4a749a:	48 8b 05 1f 64 9e 01 	mov    rax,QWORD PTR [rip+0x19e641f]        # 1e8d8c0
  4a74a1:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  4a74a5:	eb 2f                	jmp    4a74d6
  4a74a7:	48 8b 05 62 28 9e 01 	mov    rax,QWORD PTR [rip+0x19e2862]        # 1e89d10
  4a74ae:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  4a74b2:	48 8b 05 bf 2a 9e 01 	mov    rax,QWORD PTR [rip+0x19e2abf]        # 1e89f78
  4a74b9:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  4a74bd:	eb 17                	jmp    4a74d6
  4a74bf:	48 8b 05 0a 33 9e 01 	mov    rax,QWORD PTR [rip+0x19e330a]        # 1e8a7d0
  4a74c6:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  4a74ca:	48 8b 05 2f 29 9e 01 	mov    rax,QWORD PTR [rip+0x19e292f]        # 1e89e00
  4a74d1:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  4a74d5:	90                   	nop
  4a74d6:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4a74da:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  4a74de:	48 89 10             	mov    QWORD PTR [rax],rdx
  4a74e1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a74e5:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  4a74e9:	48 89 10             	mov    QWORD PTR [rax],rdx
  4a74ec:	c7 45 ec 01 00 00 00 	mov    DWORD PTR [rbp-0x14],0x1
  4a74f3:	eb 01                	jmp    4a74f6
  4a74f5:	90                   	nop
  4a74f6:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  4a74f9:	c9                   	leave
  4a74fa:	c3                   	ret
