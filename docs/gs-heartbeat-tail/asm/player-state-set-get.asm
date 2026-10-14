
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004e48fc:
  4e48fc:	55                   	push   rbp
  4e48fd:	48 89 e5             	mov    rbp,rsp
  4e4900:	48 83 ec 20          	sub    rsp,0x20
  4e4904:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4e4908:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  4e490b:	89 55 e0             	mov    DWORD PTR [rbp-0x20],edx
  4e490e:	83 7d e4 20          	cmp    DWORD PTR [rbp-0x1c],0x20
  4e4912:	75 68                	jne    4e497c
  4e4914:	c7 45 fc 00 a3 02 00 	mov    DWORD PTR [rbp-0x4],0x2a300
  4e491b:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  4e491f:	74 34                	je     4e4955
  4e4921:	48 8b 05 a0 9b 9a 01 	mov    rax,QWORD PTR [rip+0x19a9ba0]        # 1e8e4c8
  4e4928:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  4e492b:	8d 90 00 a3 02 00    	lea    edx,[rax+0x2a300]
  4e4931:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e4935:	48 05 f8 68 00 00    	add    rax,0x68f8
  4e493b:	41 b8 00 00 00 00    	mov    r8d,0x0
  4e4941:	b9 00 00 00 00       	mov    ecx,0x0
  4e4946:	be db 09 00 00       	mov    esi,0x9db
  4e494b:	48 89 c7             	mov    rdi,rax
  4e494e:	e8 bf 18 30 00       	call   7e6212
  4e4953:	eb 27                	jmp    4e497c
  4e4955:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e4959:	48 05 f8 68 00 00    	add    rax,0x68f8
  4e495f:	41 b8 00 00 00 00    	mov    r8d,0x0
  4e4965:	b9 00 00 00 00       	mov    ecx,0x0
  4e496a:	ba 00 00 00 00       	mov    edx,0x0
  4e496f:	be db 09 00 00       	mov    esi,0x9db
  4e4974:	48 89 c7             	mov    rdi,rax
  4e4977:	e8 96 18 30 00       	call   7e6212
  4e497c:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4e497f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e4983:	89 d6                	mov    esi,edx
  4e4985:	48 89 c7             	mov    rdi,rax
  4e4988:	e8 75 00 00 00       	call   4e4a02
  4e498d:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  4e4990:	0f 94 c0             	sete   al
  4e4993:	84 c0                	test   al,al
  4e4995:	75 67                	jne    4e49fe
  4e4997:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  4e499b:	74 1b                	je     4e49b8
  4e499d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e49a1:	8b 90 1c 72 08 00    	mov    edx,DWORD PTR [rax+0x8721c]
  4e49a7:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4e49aa:	09 c2                	or     edx,eax
  4e49ac:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e49b0:	89 90 1c 72 08 00    	mov    DWORD PTR [rax+0x8721c],edx
  4e49b6:	eb 1b                	jmp    4e49d3
  4e49b8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e49bc:	8b 80 1c 72 08 00    	mov    eax,DWORD PTR [rax+0x8721c]
  4e49c2:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4e49c5:	f7 d2                	not    edx
  4e49c7:	21 c2                	and    edx,eax
  4e49c9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e49cd:	89 90 1c 72 08 00    	mov    DWORD PTR [rax+0x8721c],edx
  4e49d3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e49d7:	8b 90 1c 72 08 00    	mov    edx,DWORD PTR [rax+0x8721c]
  4e49dd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e49e1:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  4e49e7:	89 c6                	mov    esi,eax
  4e49e9:	48 8b 05 f8 7f 9a 01 	mov    rax,QWORD PTR [rip+0x19a7ff8]        # 1e8c9e8
  4e49f0:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  4e49f7:	e8 64 b7 16 00       	call   650160
  4e49fc:	eb 01                	jmp    4e49ff
  4e49fe:	90                   	nop
  4e49ff:	c9                   	leave
  4e4a00:	c3                   	ret
  4e4a01:	90                   	nop
  4e4a02:	55                   	push   rbp
  4e4a03:	48 89 e5             	mov    rbp,rsp
  4e4a06:	48 83 ec 10          	sub    rsp,0x10
  4e4a0a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4e4a0e:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  4e4a11:	83 7d f4 20          	cmp    DWORD PTR [rbp-0xc],0x20
  4e4a15:	75 2b                	jne    4e4a42
  4e4a17:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4e4a1b:	48 05 f8 68 00 00    	add    rax,0x68f8
  4e4a21:	be db 09 00 00       	mov    esi,0x9db
  4e4a26:	48 89 c7             	mov    rdi,rax
  4e4a29:	e8 b4 17 30 00       	call   7e61e2
  4e4a2e:	48 8b 15 93 9a 9a 01 	mov    rdx,QWORD PTR [rip+0x19a9a93]        # 1e8e4c8
  4e4a35:	8b 52 24             	mov    edx,DWORD PTR [rdx+0x24]
  4e4a38:	39 d0                	cmp    eax,edx
  4e4a3a:	0f 9f c0             	setg   al
  4e4a3d:	0f b6 c0             	movzx  eax,al
  4e4a40:	eb 17                	jmp    4e4a59
  4e4a42:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4e4a46:	8b 90 1c 72 08 00    	mov    edx,DWORD PTR [rax+0x8721c]
  4e4a4c:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4e4a4f:	21 d0                	and    eax,edx
  4e4a51:	85 c0                	test   eax,eax
  4e4a53:	0f 95 c0             	setne  al
  4e4a56:	0f b6 c0             	movzx  eax,al
  4e4a59:	c9                   	leave
  4e4a5a:	c3                   	ret
