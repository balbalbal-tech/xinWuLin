
GS.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005f08da:
  5f08da:	55                   	push   rbp
  5f08db:	48 89 e5             	mov    rbp,rsp
  5f08de:	53                   	push   rbx
  5f08df:	48 83 ec 28          	sub    rsp,0x28
  5f08e3:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5f08e7:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  5f08eb:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5f08ef:	48 89 c7             	mov    rdi,rax
  5f08f2:	e8 f7 95 ec ff       	call   4b9eee
  5f08f7:	85 c0                	test   eax,eax
  5f08f9:	0f 94 c0             	sete   al
  5f08fc:	84 c0                	test   al,al
  5f08fe:	0f 85 05 01 00 00    	jne    5f0a09
  5f0904:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5f0908:	48 89 c7             	mov    rdi,rax
  5f090b:	e8 ac 3f ee ff       	call   4d48bc
  5f0910:	85 c0                	test   eax,eax
  5f0912:	0f 9e c0             	setle  al
  5f0915:	84 c0                	test   al,al
  5f0917:	0f 85 ef 00 00 00    	jne    5f0a0c
  5f091d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5f0921:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5f0924:	85 c0                	test   eax,eax
  5f0926:	0f 88 e3 00 00 00    	js     5f0a0f
  5f092c:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5f0930:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  5f0933:	85 c0                	test   eax,eax
  5f0935:	0f 88 d7 00 00 00    	js     5f0a12
  5f093b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5f093f:	8b 90 84 00 00 00    	mov    edx,DWORD PTR [rax+0x84]
  5f0945:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5f0949:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  5f094f:	48 8b 0d 12 d6 89 01 	mov    rcx,QWORD PTR [rip+0x189d612]        # 1e8df68
  5f0956:	48 8b 19             	mov    rbx,QWORD PTR [rcx]
  5f0959:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  5f095d:	8b 49 74             	mov    ecx,DWORD PTR [rcx+0x74]
  5f0960:	48 63 c9             	movsxd rcx,ecx
  5f0963:	48 69 c9 70 0c 00 00 	imul   rcx,rcx,0xc70
  5f096a:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  5f096e:	48 8b 59 18          	mov    rbx,QWORD PTR [rcx+0x18]
  5f0972:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  5f0976:	8b 49 7c             	mov    ecx,DWORD PTR [rcx+0x7c]
  5f0979:	48 63 c9             	movsxd rcx,ecx
  5f097c:	48 69 c9 88 1f 00 00 	imul   rcx,rcx,0x1f88
  5f0983:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  5f0987:	89 c6                	mov    esi,eax
  5f0989:	48 89 cf             	mov    rdi,rcx
  5f098c:	e8 39 ed 0d 00       	call   6cf6ca
  5f0991:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5f0994:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5f0998:	8b 80 b4 00 00 00    	mov    eax,DWORD PTR [rax+0xb4]
  5f099e:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  5f09a1:	74 72                	je     5f0a15
  5f09a3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5f09a7:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5f09aa:	89 90 b4 00 00 00    	mov    DWORD PTR [rax+0xb4],edx
  5f09b0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5f09b4:	8b 80 b4 00 00 00    	mov    eax,DWORD PTR [rax+0xb4]
  5f09ba:	85 c0                	test   eax,eax
  5f09bc:	74 5a                	je     5f0a18
  5f09be:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5f09c2:	48 89 c7             	mov    rdi,rax
  5f09c5:	e8 ca f1 00 00       	call   5ffb94
  5f09ca:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5f09ce:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5f09d2:	8b 90 b4 00 00 00    	mov    edx,DWORD PTR [rax+0xb4]
  5f09d8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5f09dc:	4c 8d 0d 9d 77 da 00 	lea    r9,[rip+0xda779d]        # 1398180
  5f09e3:	41 b8 00 00 00 00    	mov    r8d,0x0
  5f09e9:	48 8d 0d 92 77 da 00 	lea    rcx,[rip+0xda7792]        # 1398182
  5f09f0:	48 89 c6             	mov    rsi,rax
  5f09f3:	48 8b 05 ee bf 89 01 	mov    rax,QWORD PTR [rip+0x189bfee]        # 1e8c9e8
  5f09fa:	48 89 c7             	mov    rdi,rax
  5f09fd:	b8 00 00 00 00       	mov    eax,0x0
  5f0a02:	e8 33 18 ec ff       	call   4b223a
  5f0a07:	eb 10                	jmp    5f0a19
  5f0a09:	90                   	nop
  5f0a0a:	eb 0d                	jmp    5f0a19
  5f0a0c:	90                   	nop
  5f0a0d:	eb 0a                	jmp    5f0a19
  5f0a0f:	90                   	nop
  5f0a10:	eb 07                	jmp    5f0a19
  5f0a12:	90                   	nop
  5f0a13:	eb 04                	jmp    5f0a19
  5f0a15:	90                   	nop
  5f0a16:	eb 01                	jmp    5f0a19
  5f0a18:	90                   	nop
  5f0a19:	48 83 c4 28          	add    rsp,0x28
  5f0a1d:	5b                   	pop    rbx
  5f0a1e:	c9                   	leave
  5f0a1f:	c3                   	ret
