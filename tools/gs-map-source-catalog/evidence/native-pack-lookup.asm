
gs-static-inputs/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5e850 <_ZN9KPackListD1Ev@@Base+0xf8>:
  f5e850:	55                   	push   rbp
  f5e851:	48 89 e5             	mov    rbp,rsp
  f5e854:	48 81 ec 30 01 00 00 	sub    rsp,0x130
  f5e85b:	48 89 bd e8 fe ff ff 	mov    QWORD PTR [rbp-0x118],rdi
  f5e862:	48 89 b5 e0 fe ff ff 	mov    QWORD PTR [rbp-0x120],rsi
  f5e869:	48 89 95 d8 fe ff ff 	mov    QWORD PTR [rbp-0x128],rdx
  f5e870:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  f5e877:	48 83 bd e0 fe ff ff 	cmp    QWORD PTR [rbp-0x120],0x0
  f5e87e:	00 
  f5e87f:	74 62                	je     f5e8e3 <_ZN9KPackListD1Ev@@Base+0x18b>
  f5e881:	48 8b 85 e0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x120]
  f5e888:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f5e88b:	84 c0                	test   al,al
  f5e88d:	74 54                	je     f5e8e3 <_ZN9KPackListD1Ev@@Base+0x18b>
  f5e88f:	c6 85 f0 fe ff ff 2f 	mov    BYTE PTR [rbp-0x110],0x2f
  f5e896:	48 8b 85 e0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x120]
  f5e89d:	48 8d 95 f0 fe ff ff 	lea    rdx,[rbp-0x110]
  f5e8a4:	48 83 c2 01          	add    rdx,0x1
  f5e8a8:	48 89 c6             	mov    rsi,rax
  f5e8ab:	48 89 d7             	mov    rdi,rdx
  f5e8ae:	e8 df 79 ff ff       	call   f56292 <_ZN17KStateChessConfigD1Ev@@Base+0x23cc>
  f5e8b3:	48 8d 85 f0 fe ff ff 	lea    rax,[rbp-0x110]
  f5e8ba:	48 89 c7             	mov    rdi,rax
  f5e8bd:	e8 49 7f ff ff       	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  f5e8c2:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  f5e8c5:	48 8b 95 d8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x128]
  f5e8cc:	8b 4d fc             	mov    ecx,DWORD PTR [rbp-0x4]
  f5e8cf:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  f5e8d6:	89 ce                	mov    esi,ecx
  f5e8d8:	48 89 c7             	mov    rdi,rax
  f5e8db:	e8 fe fe ff ff       	call   f5e7de <_ZN9KPackListD1Ev@@Base+0x86>
  f5e8e0:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  f5e8e3:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  f5e8e6:	c9                   	leave
  f5e8e7:	c3                   	ret
  f5e8e8:	55                   	push   rbp
  f5e8e9:	48 89 e5             	mov    rbp,rsp
  f5e8ec:	41 55                	push   r13
  f5e8ee:	41 54                	push   r12
  f5e8f0:	53                   	push   rbx
  f5e8f1:	48 81 ec 98 01 00 00 	sub    rsp,0x198
  f5e8f8:	48 89 bd 68 fe ff ff 	mov    QWORD PTR [rbp-0x198],rdi
  f5e8ff:	48 89 b5 60 fe ff ff 	mov    QWORD PTR [rbp-0x1a0],rsi
  f5e906:	48 89 95 58 fe ff ff 	mov    QWORD PTR [rbp-0x1a8],rdx
  f5e90d:	89 8d 54 fe ff ff    	mov    DWORD PTR [rbp-0x1ac],ecx
  f5e913:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  f5e91a:	48 89 c7             	mov    rdi,rax
  f5e91d:	e8 50 fe ff ff       	call   f5e772 <_ZN9KPackListD1Ev@@Base+0x1a>
  f5e922:	e8 3d 31 02 00       	call   f81a64 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x120>
  f5e927:	85 c0                	test   eax,eax
  f5e929:	0f 94 c0             	sete   al
  f5e92c:	84 c0                	test   al,al
  f5e92e:	74 0a                	je     f5e93a <_ZN9KPackListD1Ev@@Base+0x1e2>
  f5e930:	bb 00 00 00 00       	mov    ebx,0x0
  f5e935:	e9 d7 03 00 00       	jmp    f5ed11 <_ZN9KPackListD1Ev@@Base+0x5b9>
  f5e93a:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  f5e93e:	48 89 c7             	mov    rdi,rax
  f5e941:	e8 8c cf 4f ff       	call   45b8d2 <_ZN6KMutexD1Ev@@Base+0x1c6>
  f5e946:	48 8b 85 60 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a0]
  f5e94d:	ba 00 00 00 00       	mov    edx,0x0
  f5e952:	be 01 00 00 00       	mov    esi,0x1
  f5e957:	48 89 c7             	mov    rdi,rax
  f5e95a:	e8 c9 81 ff ff       	call   f56b28 <_ZN17KStateChessConfigD1Ev@@Base+0x2c62>
  f5e95f:	48 89 c2             	mov    rdx,rax
  f5e962:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  f5e966:	48 89 d6             	mov    rsi,rdx
  f5e969:	48 89 c7             	mov    rdi,rax
  f5e96c:	e8 91 cf 4f ff       	call   45b902 <_ZN6KMutexD1Ev@@Base+0x1f6>
  f5e971:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  f5e975:	48 89 c7             	mov    rdi,rax
  f5e978:	e8 b5 cf 4f ff       	call   45b932 <_ZN6KMutexD1Ev@@Base+0x226>
  f5e97d:	83 f0 01             	xor    eax,0x1
  f5e980:	84 c0                	test   al,al
  f5e982:	74 25                	je     f5e9a9 <_ZN9KPackListD1Ev@@Base+0x251>
  f5e984:	48 8b 85 60 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a0]
  f5e98b:	48 89 c6             	mov    rsi,rax
  f5e98e:	48 8d 3d 3b d6 61 00 	lea    rdi,[rip+0x61d63b]        # 157bfd0 <__lzo_copyright@@Base+0x5148d>
  f5e995:	b8 00 00 00 00       	mov    eax,0x0
  f5e99a:	e8 c9 c4 4e ff       	call   44ae68 <printf@plt>
  f5e99f:	bb 00 00 00 00       	mov    ebx,0x0
  f5e9a4:	e9 5c 03 00 00       	jmp    f5ed05 <_ZN9KPackListD1Ev@@Base+0x5ad>
  f5e9a9:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  f5e9ad:	48 89 c7             	mov    rdi,rax
  f5e9b0:	e8 95 cf 4f ff       	call   45b94a <_ZN6KMutexD1Ev@@Base+0x23e>
  f5e9b5:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f5e9b8:	48 83 c2 48          	add    rdx,0x48
  f5e9bc:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  f5e9bf:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  f5e9c3:	48 8b b5 58 fe ff ff 	mov    rsi,QWORD PTR [rbp-0x1a8]
  f5e9ca:	41 b9 40 00 00 00    	mov    r9d,0x40
  f5e9d0:	49 89 d0             	mov    r8,rdx
  f5e9d3:	48 8d 0d 19 d6 61 00 	lea    rcx,[rip+0x61d619]        # 157bff3 <__lzo_copyright@@Base+0x514b0>
  f5e9da:	48                   	rex.W
  f5e9db:	8d                   	.byte 0x8d
  f5e9dc:	15                   	.byte 0x15
  f5e9dd:	13 d6                	adc    edx,esi
  f5e9df:	61                   	(bad)
