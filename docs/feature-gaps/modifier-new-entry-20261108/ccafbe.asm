Static verified ELF disassembly; nearest-symbol annotations removed.

  ccafbe:	55                   	push   rbp
  ccafbf:	48 89 e5             	mov    rbp,rsp
  ccafc2:	53                   	push   rbx
  ccafc3:	48 83 ec 58          	sub    rsp,0x58
  ccafc7:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  ccafcb:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  ccafcf:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  ccafd3:	48 89 4d a0          	mov    QWORD PTR [rbp-0x60],rcx
  ccafd7:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  ccafdc:	75 4d                	jne    ccb02b
  ccafde:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  ccafe2:	48 89 c7             	mov    rdi,rax
  ccafe5:	e8 1a eb ff ff       	call   cc9b04
  ccafea:	48 3b 45 a8          	cmp    rax,QWORD PTR [rbp-0x58]
  ccafee:	74 3b                	je     ccb02b
  ccaff0:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  ccaff4:	48 89 c7             	mov    rdi,rax
  ccaff7:	e8 04 ea ff ff       	call   cc9a00
  ccaffc:	48 89 c3             	mov    rbx,rax
  ccafff:	48 8b 55 a0          	mov    rdx,QWORD PTR [rbp-0x60]
  ccb003:	48 8d 45 cf          	lea    rax,[rbp-0x31]
  ccb007:	48 89 d6             	mov    rsi,rdx
  ccb00a:	48 89 c7             	mov    rdi,rax
  ccb00d:	e8 3e f9 ff ff       	call   cca950
  ccb012:	48 89 c1             	mov    rcx,rax
  ccb015:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  ccb019:	48 89 da             	mov    rdx,rbx
  ccb01c:	48 89 ce             	mov    rsi,rcx
  ccb01f:	48 89 c7             	mov    rdi,rax
  ccb022:	e8 79 9a 79 ff       	call   464aa0
  ccb027:	84 c0                	test   al,al
  ccb029:	74 07                	je     ccb032
  ccb02b:	b8 01 00 00 00       	mov    eax,0x1
  ccb030:	eb 05                	jmp    ccb037
  ccb032:	b8 00 00 00 00       	mov    eax,0x0
  ccb037:	88 45 e7             	mov    BYTE PTR [rbp-0x19],al
  ccb03a:	48 8b 55 a0          	mov    rdx,QWORD PTR [rbp-0x60]
  ccb03e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  ccb042:	48 89 d6             	mov    rsi,rdx
  ccb045:	48 89 c7             	mov    rdi,rax
  ccb048:	e8 d5 07 00 00       	call   ccb822
  ccb04d:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  ccb051:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  ccb055:	48 8d 48 08          	lea    rcx,[rax+0x8]
  ccb059:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  ccb05d:	0f b6 45 e7          	movzx  eax,BYTE PTR [rbp-0x19]
  ccb061:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  ccb065:	48 89 de             	mov    rsi,rbx
  ccb068:	89 c7                	mov    edi,eax
  ccb06a:	e8 e9 0f 78 ff       	call   44c058
  ccb06f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  ccb073:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  ccb077:	48 8d 50 01          	lea    rdx,[rax+0x1]
  ccb07b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  ccb07f:	48 89 50 28          	mov    QWORD PTR [rax+0x28],rdx
  ccb083:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  ccb087:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  ccb08b:	48 89 d6             	mov    rsi,rdx
  ccb08e:	48 89 c7             	mov    rdi,rax
  ccb091:	e8 12 eb ff ff       	call   cc9ba8
  ccb096:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  ccb09a:	48 83 c4 58          	add    rsp,0x58
  ccb09e:	5b                   	pop    rbx
  ccb09f:	c9                   	leave
  ccb0a0:	c3                   	ret
