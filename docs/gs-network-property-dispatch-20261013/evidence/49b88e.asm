
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000049b88e <_ZN6KMutexD1Ev@@Base+0x40182>:
  49b88e:	55                   	push   rbp
  49b88f:	48 89 e5             	mov    rbp,rsp
  49b892:	53                   	push   rbx
  49b893:	48 83 ec 38          	sub    rsp,0x38
  49b897:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  49b89b:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  49b89e:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  49b8a2:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  49b8a5:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  49b8a9:	0f 88 a3 00 00 00    	js     49b952 <_ZN6KMutexD1Ev@@Base+0x40246>
  49b8af:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  49b8b3:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  49b8b6:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  49b8b9:	0f 8e 93 00 00 00    	jle    49b952 <_ZN6KMutexD1Ev@@Base+0x40246>
  49b8bf:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  49b8c4:	0f 84 88 00 00 00    	je     49b952 <_ZN6KMutexD1Ev@@Base+0x40246>
  49b8ca:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  49b8ce:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49b8d1:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  49b8d4:	48 98                	cdqe
  49b8d6:	48 c1 e0 03          	shl    rax,0x3
  49b8da:	48 89 c1             	mov    rcx,rax
  49b8dd:	48 c1 e1 04          	shl    rcx,0x4
  49b8e1:	48 01 c8             	add    rax,rcx
  49b8e4:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  49b8e8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  49b8eb:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  49b8ef:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  49b8f4:	74 5c                	je     49b952 <_ZN6KMutexD1Ev@@Base+0x40246>
  49b8f6:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  49b8fa:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  49b8fd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  49b901:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  49b904:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  49b907:	48 98                	cdqe
  49b909:	48 c1 e0 03          	shl    rax,0x3
  49b90d:	48 89 c6             	mov    rsi,rax
  49b910:	48 c1 e6 04          	shl    rsi,0x4
  49b914:	48 01 f0             	add    rax,rsi
  49b917:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  49b91b:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  49b91e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  49b922:	48 8b 30             	mov    rsi,QWORD PTR [rax]
  49b925:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  49b928:	48 98                	cdqe
  49b92a:	48 c1 e0 03          	shl    rax,0x3
  49b92e:	48 89 c7             	mov    rdi,rax
  49b931:	48 c1 e7 04          	shl    rdi,0x4
  49b935:	48 01 f8             	add    rax,rdi
  49b938:	48 8d 04 06          	lea    rax,[rsi+rax*1]
  49b93c:	48 83 c0 08          	add    rax,0x8
  49b940:	48 89 de             	mov    rsi,rbx
  49b943:	48 89 c7             	mov    rdi,rax
  49b946:	e8 bb af 00 00       	call   4a6906 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0xcca>
  49b94b:	85 c0                	test   eax,eax
  49b94d:	0f 95 c0             	setne  al
  49b950:	eb 05                	jmp    49b957 <_ZN6KMutexD1Ev@@Base+0x4024b>
  49b952:	b8 00 00 00 00       	mov    eax,0x0
  49b957:	48 83 c4 38          	add    rsp,0x38
  49b95b:	5b                   	pop    rbx
  49b95c:	c9                   	leave
  49b95d:	c3                   	ret
