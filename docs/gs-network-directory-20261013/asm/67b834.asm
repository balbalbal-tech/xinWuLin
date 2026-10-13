
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000067b834:
  67b834:	55                   	push   rbp
  67b835:	48 89 e5             	mov    rbp,rsp
  67b838:	53                   	push   rbx
  67b839:	48 83 ec 38          	sub    rsp,0x38
  67b83d:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  67b841:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  67b845:	89 55 cc             	mov    DWORD PTR [rbp-0x34],edx
  67b848:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  67b84c:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  67b84f:	88 45 ef             	mov    BYTE PTR [rbp-0x11],al
  67b852:	80 7d ef 73          	cmp    BYTE PTR [rbp-0x11],0x73
  67b856:	77 06                	ja     67b85e
  67b858:	80 7d ef 1f          	cmp    BYTE PTR [rbp-0x11],0x1f
  67b85c:	77 1b                	ja     67b879
  67b85e:	48 8d 3d eb 22 d3 00 	lea    rdi,[rip+0xd322eb]        # 13adb50
  67b865:	b8 00 00 00 00       	mov    eax,0x0
  67b86a:	e8 f5 36 8e 00       	call   f5ef64
  67b86f:	b8 00 00 00 00       	mov    eax,0x0
  67b874:	e9 a3 00 00 00       	jmp    67b91c
  67b879:	0f b6 45 ef          	movzx  eax,BYTE PTR [rbp-0x11]
  67b87d:	8d 50 e1             	lea    edx,[rax-0x1f]
  67b880:	48 8b 05 89 26 81 01 	mov    rax,QWORD PTR [rip+0x1812689]        # 1e8df10
  67b887:	48 63 d2             	movsxd rdx,edx
  67b88a:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  67b88d:	83 f8 ff             	cmp    eax,0xffffffff
  67b890:	75 14                	jne    67b8a6
  67b892:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  67b896:	48 83 c0 01          	add    rax,0x1
  67b89a:	0f b7 00             	movzx  eax,WORD PTR [rax]
  67b89d:	83 c0 01             	add    eax,0x1
  67b8a0:	66 89 45 ec          	mov    WORD PTR [rbp-0x14],ax
  67b8a4:	eb 18                	jmp    67b8be
  67b8a6:	0f b6 45 ef          	movzx  eax,BYTE PTR [rbp-0x11]
  67b8aa:	8d 50 e1             	lea    edx,[rax-0x1f]
  67b8ad:	48 8b 05 5c 26 81 01 	mov    rax,QWORD PTR [rip+0x181265c]        # 1e8df10
  67b8b4:	48 63 d2             	movsxd rdx,edx
  67b8b7:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  67b8ba:	66 89 45 ec          	mov    WORD PTR [rbp-0x14],ax
  67b8be:	0f b7 45 ec          	movzx  eax,WORD PTR [rbp-0x14]
  67b8c2:	3b 45 cc             	cmp    eax,DWORD PTR [rbp-0x34]
  67b8c5:	74 50                	je     67b917
  67b8c7:	48 8b 05 f2 18 81 01 	mov    rax,QWORD PTR [rip+0x18118f2]        # 1e8d1c0
  67b8ce:	48 8d 80 00 5c 03 00 	lea    rax,[rax+0x35c00]
  67b8d5:	48 89 c7             	mov    rdi,rax
  67b8d8:	b8 00 00 00 00       	mov    eax,0x0
  67b8dd:	e8 82 36 8e 00       	call   f5ef64
  67b8e2:	0f b7 4d ec          	movzx  ecx,WORD PTR [rbp-0x14]
  67b8e6:	0f b6 55 ef          	movzx  edx,BYTE PTR [rbp-0x11]
  67b8ea:	48 8b 05 cf 18 81 01 	mov    rax,QWORD PTR [rip+0x18118cf]        # 1e8d1c0
  67b8f1:	48 8d 80 00 5d 03 00 	lea    rax,[rax+0x35d00]
  67b8f8:	8b 5d cc             	mov    ebx,DWORD PTR [rbp-0x34]
  67b8fb:	41 89 d8             	mov    r8d,ebx
  67b8fe:	48 89 c6             	mov    rsi,rax
  67b901:	bf 01 00 00 00       	mov    edi,0x1
  67b906:	b8 00 00 00 00       	mov    eax,0x0
  67b90b:	e8 28 a2 25 00       	call   8d5b38
  67b910:	b8 00 00 00 00       	mov    eax,0x0
  67b915:	eb 05                	jmp    67b91c
  67b917:	b8 01 00 00 00       	mov    eax,0x1
  67b91c:	48 83 c4 38          	add    rsp,0x38
  67b920:	5b                   	pop    rbx
  67b921:	c9                   	leave
  67b922:	c3                   	ret
